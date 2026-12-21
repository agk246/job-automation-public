using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Resume.Pipeline;
using static JobAutomation.Application.Resume.Pipeline.ResumeFormatter;
using JobAutomation.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace JobAutomation.Application.Resume.Commands;

public record OptimizeResumeCommand(
    string UserId,
    string ResumeText,
    Guid? JobId = null,
    string? RawJobText = null) : IRequest<OptimizeResumeResult>;

public record GapAssessmentItem(
    string Requirement,
    string YourProfile,
    string GapLevel); // "Strong" | "Moderate" | "Critical" | "Weak"

public record JobInsights(
    List<string> TechSkills,
    List<string> SoftSkills,
    List<string> KeyResponsibilities,
    string YearsRequired,
    List<string> ExperienceSignals,
    List<string> DomainKeywords,
    List<string> SenioritySignals);

public record OptimizeResumeResult(
    Guid VersionId,
    string TailoredResume,
    List<string> MatchedSkills,
    List<string> MissingSkills,
    List<string> Suggestions,
    int MatchScoreBefore,
    int MatchScoreAfter,
    List<GapAssessmentItem> GapAssessment,
    JobInsights? JobInsights,
    SkillCoverageReport? SkillCoverage,
    List<ClassifiedSkill> ClassifiedSkills,
    int OptimizationAttempts = 1);

public class OptimizeResumeCommandHandler(
    IAppDbContext db,
    IAIService ai,
    ISkillLearningRepository skillRepo,
    ISkillSynonymRepository synonymRepo,
    ISkillEquivalenceRepository equivalenceRepo,
    IEmbeddingCacheRepository embeddingCache,
    EmbeddingOptions embeddingOptions,
    ILogger<OptimizeResumeCommandHandler> logger)
    : IRequestHandler<OptimizeResumeCommand, OptimizeResumeResult>
{
  public async Task<OptimizeResumeResult> Handle(OptimizeResumeCommand cmd, CancellationToken ct)
  {
    // ── Step 1: Resolve JobContext ────────────────────────────────────
    Job? job = null;
    JobContext jobCtx;

    if (cmd.JobId.HasValue)
    {
      job = await db.Jobs.FirstOrDefaultAsync(j => j.Id == cmd.JobId.Value, ct);
      jobCtx = job is not null
          ? JobContext.FromJob(job)
          : JobContext.FromRawText(cmd.RawJobText ?? string.Empty);
    }
    else
    {
      jobCtx = JobContext.FromRawText(cmd.RawJobText ?? string.Empty);
    }

    logger.LogInformation("[OptimizeResume] Step 1: JobContext resolved. Title={Title} DescLen={DescLen} CombinedLen={CombinedLen}",
        string.IsNullOrWhiteSpace(jobCtx.Title) ? "[NOT PROVIDED]" : jobCtx.Title,
        jobCtx.Description.Length,
        jobCtx.CombinedText.Length);

    if (jobCtx.CombinedText.Length == 0)
      logger.LogWarning("[OptimizeResume] WARNING: Empty job context — optimization has no target role to work from!");

    // ── Step 1a: Load user skill profile from settings ────────────────────
    var userSettings = await db.UserSettings
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.UserId == cmd.UserId, ct);

    UserSkillProfile? userProfile = null;
    if (userSettings is not null &&
        (!string.IsNullOrWhiteSpace(userSettings.PrimarySkillsCsv) ||
         !string.IsNullOrWhiteSpace(userSettings.SecondarySkillsCsv)))
    {
      userProfile = new UserSkillProfile(
          ParseCsv(userSettings.PrimarySkillsCsv),
          ParseCsv(userSettings.SecondarySkillsCsv),
          userSettings.PreferredJobTitle);
    }

    // ── Step 1b: Load global DB categories + normalise skill grouping ─────
    // GetAllCategoriesAsync is cached (10-min TTL) — safe to call every request.
    // DB-verified categories ensure every known tech is placed in the correct
    // group before the AI sees the resume.
    var globalDbCategories = await skillRepo.GetAllCategoriesAsync(ct);

    var normalizedResumeText = SkillSectionNormalizer.Normalize(
        cmd.ResumeText,
        globalDbCategories.Count > 0 ? globalDbCategories : null);

    // ── Step 1c: Extract structured metadata from the candidate's resume ─
    // Fast, deterministic — no AI call. Used to build CANDIDATE PROFILE block in prompts.
    var resumeMetadata = ResumeMetadataExtractor.Extract(normalizedResumeText);

    // ── Step 1d: Load DB maps (synonym, equivalence, skill flags — all cached 10 min) ──
    var synonymMap          = await synonymRepo.GetMapAsync(ct);
    var equivalenceMapRaw   = await equivalenceRepo.GetMapAsync(ct);
    var skillFlags          = await skillRepo.GetSkillFlagsAsync(ct);
    // Use null when DB not seeded yet — ResumeSkillMapper falls back to TransferabilityMap
    var equivalenceMap      = equivalenceMapRaw.Count > 0 ? equivalenceMapRaw : null;

    // ── Step 2: Regex keyword extraction (for matched/missing skill lists) ─
    var keywords = ResumeKeywordExtractor.Extract(jobCtx);
    var matchBefore = ResumeSkillMatcher.Match(keywords, normalizedResumeText);
    // Score is computed later from the richer coverage-based model (Step 10)

    // DIAGNOSTIC LOGGING
    logger.LogInformation("[OptimizeResume] Step 2: Keyword extraction complete");
    logger.LogInformation("  Tech Keywords: {TechKeywords}", string.Join(", ", keywords.TechKeywords.Take(10)));
    logger.LogInformation("  Match Before - Matched: {MatchedSkills}", string.Join(", ", matchBefore.MatchedSkills.Take(5)));

    // ── Step 3: AI structured extraction ─────────────────────────────
    var extractionTask = ai.ExtractJobAsync(jobCtx.CombinedText, ct);

    // ── Step 4: Await AI extraction ───────────────────────────────────
    var jobExtraction = await extractionTask;

    // Fallback: if AI returned nothing, seed from regex keywords
    if (jobExtraction.AllSkills.Count == 0)
    {
      jobExtraction = new JobExtractionResult(
                          keywords.TechKeywords,     // TechnicalSkills
                          [],                        // Tools
                          keywords.SoftKeywords,     // SoftSkills
                          [],                        // Responsibilities
                          [],                        // ClassifiedSkills
                          [],                        // DomainKeywords
                          [],                        // SenioritySignals
                          []                         // RequiredRoles
                      );
    }
    else
    {
      // Normalise extracted skills: canonical synonyms + deduplication.
      // DB map is merged with seeds; new unseen variants are auto-recorded (fire-and-forget).
      jobExtraction = jobExtraction with
      {
        TechnicalSkills = SkillNormalizer.Normalize(jobExtraction.TechnicalSkills, synonymMap),
        Tools           = SkillNormalizer.Normalize(jobExtraction.Tools, synonymMap),
        SoftSkills      = SkillNormalizer.Normalize(jobExtraction.SoftSkills, synonymMap),
      };

      // Auto-record any new variant patterns detected (version-stripped, js-suffix, etc.)
      var allRaw = jobExtraction.TechnicalSkills.Concat(jobExtraction.Tools);
      foreach (var (raw, canonical) in SkillNormalizer.DetectNewVariants(allRaw, synonymMap))
        _ = synonymRepo.RecordVariantAsync(raw, canonical, "auto", ct);
    }

    // ── Step 4b: Collect all extracted skills ────────────────────────
    // SkillSanitizer removes geographic names, posting dates, job titles,
    // salary ranges, and other boilerplate that the AI occasionally picks up.
    // Soft skills are kept for classification display but recorded separately.
    var techSkills = jobExtraction.AllSkills          // TechnicalSkills + Tools only
        .Select(SkillSanitizer.Normalize)
        .Where(SkillSanitizer.IsValid)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var softSkills = jobExtraction.SoftSkills
        .Select(SkillSanitizer.Normalize)
        .Where(s => SkillSanitizer.IsValid(s) && !techSkills.Contains(s, StringComparer.OrdinalIgnoreCase))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    // Combined list used for classification and coverage mapping
    var allExtractedSkills = techSkills
        .Concat(softSkills)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    // ── Step 4c: Record + augment from skill memory ──────────────────
    var jobDomain = ResumeOptimizationTrainer.DetectDomain(jobCtx);

    // Only persist TECHNICAL skills to DiscoveredSkills — soft skills / capabilities
    // (work under pressure, collaborative, independence…) pollute the skill-learning
    // loop and do not help future resume optimization.
    // CancellationToken.None: the HTTP request token is cancelled when the response
    // is sent, which would abort this background write before it completes.
    if (techSkills.Count > 0)
      _ = skillRepo.RecordSkillsAsync(techSkills, "JobDescription", jobDomain, CancellationToken.None);

    // Load market-frequent skills for this domain (seen ≥ 3 times in past JDs).
    // Merge into jobExtraction so the coverage mapper and prompt builder see them —
    // this makes the optimizer aware of high-demand skills even if the current JD
    // is vague or uses different phrasing.
    var frequentSkills = await skillRepo.GetFrequentSkillsAsync(jobDomain, minFrequency: 3, ct);
    if (frequentSkills.Count > 0)
    {
      var newFromMemory = frequentSkills
          .Select(d => d.Skill)
          .Where(s => !allExtractedSkills.Contains(s, StringComparer.OrdinalIgnoreCase))
          .ToList();

      if (newFromMemory.Count > 0)
      {
        jobExtraction = jobExtraction with
        {
          TechnicalSkills = [..jobExtraction.TechnicalSkills, ..newFromMemory]
        };
        // Also extend allExtractedSkills so market-frequent skills go through
        // GetCategoriesAsync + ClassifySkillsAsync instead of being silently skipped.
        allExtractedSkills = [..allExtractedSkills, ..newFromMemory];
      }
    }

    // ── Step 4d: Classify extracted skills (DB cache + AI fallback) ──
    // Load already-classified skills from DB (avoids redundant AI calls)
    var cachedCategories = allExtractedSkills.Count > 0
        ? await skillRepo.GetCategoriesAsync(allExtractedSkills, jobDomain, ct)
        : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    // Merge global DB categories as a fallback — domain-specific rows already in
    // cachedCategories take priority (TryAdd only adds if the key is not present).
    foreach (var kvp in globalDbCategories)
      cachedCategories.TryAdd(kvp.Key, kvp.Value);

    // Convert cached category strings back to ClassifiedSkill records
    var cachedClassified = cachedCategories
        .Select(kv => new ClassifiedSkill(
            kv.Key,
            Enum.TryParse<SkillCategory>(kv.Value, ignoreCase: true, out var cat) ? cat : SkillCategory.Other))
        .ToList();

    // Only send uncached skills to AI
    var uncachedSkills = jobExtraction.ClassifiedSkills.Count > 0
        ? []     // ExtractJobAsync already returned inline classifications — use those
        : allExtractedSkills
            .Where(s => !cachedCategories.ContainsKey(s))
            .ToList();

    var classifyTask = uncachedSkills.Count > 0
        ? ai.ClassifySkillsAsync(uncachedSkills, ct)
        : Task.FromResult(jobExtraction.ClassifiedSkills.Count > 0
            ? jobExtraction.ClassifiedSkills
            : new List<ClassifiedSkill>());

    // ── Step 5: Evidence-based skill coverage map ─────────────────────
    var coverageReport = ResumeSkillMapper.Map(jobExtraction, normalizedResumeText, equivalenceMap);

    // Derive flat lists for the prompt builder
    var coverageForPrompt = new SkillCoverageResult(
        coverageReport.Direct,
        coverageReport.Partial,
        coverageReport.Gaps);

    // DIAGNOSTIC LOGGING
    logger.LogInformation("[OptimizeResume] Step 5: Skill coverage mapping complete");
    logger.LogInformation("  Direct matches: {DirectMatches}", string.Join(", ", coverageReport.Direct.Take(5)));
    logger.LogInformation("  Partial matches: {PartialMatches}", string.Join(", ", coverageReport.Partial.Take(5)));
    logger.LogInformation("  Gaps: {Gaps}", string.Join(", ", coverageReport.Gaps.Take(5)));

    // ── Step 6: Match JD role against candidate's resume roles ───────
    var roleMatch = JobRoleMatcher.Match(
        jobCtx.Title,
        jobExtraction.RequiredRoles,
        resumeMetadata);

    // ── Step 6b: Build job analysis for prompt builder ────────────────
    var jobAnalysisForPrompt = new JobAnalysis(
        jobExtraction.TechnicalSkills,
        jobExtraction.SoftSkills,
        jobExtraction.Responsibilities,
        keywords.ExperienceSignals.FirstOrDefault() ?? string.Empty,
        jobExtraction.SenioritySignals.FirstOrDefault() ?? string.Empty,
        jobExtraction.DomainKeywords,
        jobExtraction.SenioritySignals,
        roleMatch);

    // ── Step 7: Detect project-style resume and branch pipeline ───────
    FormattedResume formatted;
    SkillCoverageReport? coverageAfterTraining = null;
    var optimizationAttempts = 1;
    var parsed = ResumeProjectParser.TryParse(normalizedResumeText);

    if (parsed is not null && parsed.Projects.Count > 0)
    {
      // ── TWO-PHASE pipeline for project-based resumes ─────────────
      // Phase A: rewrite Summary + Skills only (AI cannot touch project blocks)
      var headerPrompt = ResumePromptBuilder.BuildHeaderOnly(
          jobCtx, parsed.PreProjectContent, coverageForPrompt, jobAnalysisForPrompt, resumeMetadata);

      // One AI call per project — guarantees every project is fully processed.
      // All calls (header + each project) run in parallel with Task.WhenAll.
      var headerTask = ai.OptimizeResumeAsync(headerPrompt.SystemPrompt, headerPrompt.UserPrompt, ct);

      var projectTasks = parsed.Projects
          .Select(p =>
          {
            var prompt = ResumePromptBuilder.BuildSingleProjectTranslation(
                p, coverageForPrompt, jobAnalysisForPrompt, jobCtx, resumeMetadata);
            return ai.OptimizeResumeAsync(prompt.SystemPrompt, prompt.UserPrompt, ct);
          })
          .ToList();

      // Await header and all project translations together
      await Task.WhenAll([headerTask, ..projectTasks]);

      var headerOutput = await headerTask;

      // Phase B: parse each project's response individually
      var translatedOutlines          = new List<string>();
      var translatedResponsibilities  = new List<string>();
      var translatedTechLines         = new List<string>();
      var translatedRoles             = new List<string>();

      for (var i = 0; i < parsed.Projects.Count; i++)
      {
        var projectOutput = await projectTasks[i];
        var (outline, resp, tech, role) =
            ResumePromptBuilder.ParseSingleProjectResponse(projectOutput, parsed.Projects[i]);
        translatedOutlines.Add(outline);
        translatedResponsibilities.Add(resp);
        translatedTechLines.Add(tech);
        translatedRoles.Add(role);
      }

      // Reconstruct: original project structure + AI-translated/rewritten content
      var reconstructed = ResumeProjectParser.Reconstruct(
          string.IsNullOrWhiteSpace(headerOutput) ? parsed.PreProjectContent : headerOutput,
          parsed.Projects,
          translatedOutlines,
          translatedResponsibilities,
          translatedTechLines,
          parsed.PostProjectContent,
          translatedRoles);

      formatted = ResumeFormatter.Format(reconstructed, matchBefore, skillFlags);

      // Post-processing pass 1: normalise skill group membership
      var normalizedProject = SkillSectionNormalizer.Normalize(formatted.ResumeText);
      if (!ReferenceEquals(normalizedProject, formatted.ResumeText))
        formatted = formatted with { ResumeText = normalizedProject };

      // Post-processing pass 2: inject DIRECT/PARTIAL skills still missing after AI
      var eligibleForProjectPath = coverageReport.Direct.Concat(coverageReport.Partial).ToList();
      var enrichedProject = ResumeSkillSectionEnricher.Enrich(formatted.ResumeText, eligibleForProjectPath);
      if (!ReferenceEquals(enrichedProject, formatted.ResumeText))
        formatted = formatted with { ResumeText = enrichedProject };

      // Post-processing pass 3: inject GAP skills into SKILLS section + RESPONSIBILITIES blocks
      var gapProject = ResumeGapInjector.Inject(formatted.ResumeText, coverageReport.Gaps, resumeMetadata);
      if (!ReferenceEquals(gapProject, formatted.ResumeText))
        formatted = formatted with { ResumeText = gapProject };
    }
    else
    {
      // ── STANDARD pipeline — iterative training loop ───────────────
      // Up to 3 prompt variations; stops when score ≥ 90 or attempts exhausted.
      var trainingResult = await ResumeOptimizationTrainer.TrainAsync(
          jobCtx,
          normalizedResumeText,
          coverageForPrompt,
          jobAnalysisForPrompt,
          jobExtraction,
          matchBefore,
          ai,
          ct,
          skillRepo,
          userProfile,
          resumeMetadata,
          skillFlags,
          equivalenceMap,
          logger,
          dbCategories: cachedCategories,
          embeddingCache: embeddingCache,
          embeddingModel: embeddingOptions.ModelName);

      optimizationAttempts = Math.Max(trainingResult.AttemptNumber, 1);

      if (trainingResult.Score == 0 && trainingResult.AttemptNumber == 0)
      {
        // All AI calls returned empty — fall back to the original resume with guidance
        var suggestions = new List<string>();
        if (coverageReport.Direct.Count > 0)
          suggestions.Add($"Highlight these matched skills prominently: {string.Join(", ", coverageReport.Direct)}");
        if (coverageReport.Partial.Count > 0)
          suggestions.Add($"Reframe existing experience to use these terms: {string.Join(", ", coverageReport.Partial)}");
        if (coverageReport.Gaps.Count > 0)
          suggestions.AddRange(coverageReport.Gaps.Take(10).Select(s => $"Weave in: {s}"));
        if (suggestions.Count == 0)
          suggestions.Add("Resume appears well-matched for this role.");

        // DIAGNOSTIC LOGGING
        logger.LogWarning("[OptimizeResume] Step 8: AI training returned empty result! Using fallback suggestions: {SuggestionCount}",
            suggestions.Count);

        formatted = new FormattedResume(cmd.ResumeText, suggestions);
      }
      else
      {
        // DIAGNOSTIC LOGGING
        logger.LogInformation("[OptimizeResume] Step 8: AI training complete. Attempts: {Attempts}, Score: {Score}, Suggestions: {SuggestionCount}",
            trainingResult.AttemptNumber, trainingResult.Score, trainingResult.Suggestions.Count);

        formatted             = new FormattedResume(trainingResult.ResumeText, trainingResult.Suggestions);
        coverageAfterTraining = trainingResult.Coverage; // reuse — avoids duplicate Map() call
      }
    }

    // ── Step 9: Merge AI-classified + DB-cached classifications ─────
    var aiClassified     = await classifyTask;
    var classifiedSkills = aiClassified
        .Concat(cachedClassified)
        .Where(c => SkillSanitizer.IsValid(c.Skill))  // strip locations/dates/titles that slipped through
        .DistinctBy(c => c.Skill, StringComparer.OrdinalIgnoreCase)
        .ToList();
    jobExtraction = jobExtraction with { ClassifiedSkills = classifiedSkills };

    // ── Step 9b: Final normalization pass with AI-verified categories ──
    // Now that AI classification is complete, re-run the skill section
    // normalizer with the full verified map so every skill lands in the
    // correct group — no manual keyword list needed for this pass.
    if (classifiedSkills.Count > 0)
    {
      var aiCategoryMap = classifiedSkills
          .ToDictionary(cs => cs.Skill, cs => cs.Category.ToString(), StringComparer.OrdinalIgnoreCase);

      var finalNormalized = SkillSectionNormalizer.Normalize(formatted.ResumeText, aiCategoryMap);
      if (!ReferenceEquals(finalNormalized, formatted.ResumeText))
        formatted = formatted with { ResumeText = finalNormalized };
    }

    // ── Step 10: Score using updated formula (v2) ────────────────────────
    // Formula: (direct×1.0 + transferable×0.6 + complementary×0.3) / total × 100
    //   DIRECT        = 1.0  (verbatim / alias match)
    //   TRANSFERABLE  = 0.6  (known equivalent — was 0.5 in v1)
    //   COMPLEMENTARY = 0.3  (foundation/engineering GAP skill — new in v2)
    //   IRRELEVANT    = 0.0
    var matchAfter  = ResumeSkillMatcher.Match(keywords, formatted.ResumeText);
    var scoreBefore = ResumeOptimizationTrainer.ComputeScore(coverageReport);

    // For the standard path the trainer already computed coverageAfter; re-use it.
    // For the project path, compute it now from the reconstructed resume.
    var coverageAfter = coverageAfterTraining
        ?? ResumeSkillMapper.Map(jobExtraction, formatted.ResumeText, equivalenceMap);

    var scoreAfter = ResumeOptimizationTrainer.ComputeScore(coverageAfter);

    // Floor: never report scoreAfter lower than scoreBefore
    if (scoreAfter < scoreBefore) scoreAfter = scoreBefore;

    // DIAGNOSTIC LOGGING
    logger.LogInformation("[OptimizeResume] Step 10: Scoring complete. Score Before: {ScoreBefore}, Score After: {ScoreAfter}",
        scoreBefore, scoreAfter);
    logger.LogInformation("  Coverage Before - Direct: {DirectCount}, Partial: {PartialCount}, Gaps: {GapsCount}",
        coverageReport.Direct.Count, coverageReport.Partial.Count, coverageReport.Gaps.Count);
    logger.LogInformation("  Coverage After - Direct: {DirectCount}, Partial: {PartialCount}, Gaps: {GapsCount}",
        coverageAfter.Direct.Count, coverageAfter.Partial.Count, coverageAfter.Gaps.Count);

    // ── Step 10b: Feed gap + match outcomes back to skill learning repo ─
    // Fire-and-forget — CancellationToken.None so the HTTP request token
    // cancelling on response-send doesn't abort this background write.
    _ = skillRepo.RecordOptimizationFeedbackAsync(
            coverageAfter.Gaps,
            [..coverageAfter.Direct, ..coverageAfter.Partial],
            jobDomain,
            CancellationToken.None);

    // ── Step 10: Build gap assessment from evidence-rich coverage ─────
    var requiredSet = ResumeKeywordExtractor.Extract(
        jobCtx.RequiredSkills + "\n" + jobCtx.RolesAndResponsibilities).TechKeywords
        .ToHashSet(StringComparer.OrdinalIgnoreCase);

    // Augment with AI-extracted skills for accurate Critical vs Weak classification
    foreach (var s in jobExtraction.TechnicalSkills) requiredSet.Add(s);

    var niceSet = ResumeKeywordExtractor.Extract(jobCtx.NiceToHaveSkills).TechKeywords
        .ToHashSet(StringComparer.OrdinalIgnoreCase);

    // Use post-optimization coverage so skills the AI added show as matched, not GAP
    var gapAssessment = BuildGapAssessment(coverageAfter, requiredSet, niceSet);
    var jobInsights   = BuildJobInsights(keywords, jobExtraction);

    // ── Step 11: Prepend critical gap recommendation to suggestions ───
    var criticalGaps = gapAssessment.Where(g => g.GapLevel == "Critical").ToList();
    if (criticalGaps.Count > 0)
    {
      var worstGaps = string.Join(", ", criticalGaps.Take(3).Select(g => g.Requirement));
      var recommendation = criticalGaps.Count == 1
          ? $"CRITICAL GAP: '{criticalGaps[0].Requirement}' is a hard requirement not found in your resume. " +
            $"Before applying, add any hands-on exposure, a portfolio project, or a certification to address this gap."
          : $"CRITICAL GAPS ({criticalGaps.Count}): {worstGaps}{(criticalGaps.Count > 3 ? "..." : "")} are hard requirements missing from your resume. " +
            $"Address the most important one with a portfolio project or certification before applying.";

      formatted = formatted with { Suggestions = [recommendation, ..formatted.Suggestions] };
    }

    // ── Step 12: Persist version ──────────────────────────────────────
    var version = new ResumeVersion
    {
      UserId            = cmd.UserId,
      JobId             = cmd.JobId,
      JobTitle          = job?.Title ?? string.Empty,
      Company           = job?.Company ?? string.Empty,
      OriginalResume    = cmd.ResumeText,
      JobDescription    = jobCtx.CombinedText,
      ExtractedKeywords = JsonSerializer.Serialize(keywords.TechKeywords),
      MatchedSkills     = JsonSerializer.Serialize(matchAfter.MatchedSkills),
      MissingSkills     = JsonSerializer.Serialize(matchAfter.MissingSkills),
      MatchScoreBefore  = scoreBefore,
      MatchScoreAfter   = scoreAfter,
      TailoredResume    = formatted.ResumeText,
      Suggestions       = string.Join("\n", formatted.Suggestions),
    };

    db.ResumeVersions.Add(version);

    // ── Step 12b: Upsert JobApplication so the optimized resume appears on the Applications page ─
    if (cmd.JobId.HasValue)
    {
      var existingApp = await db.JobApplications
          .FirstOrDefaultAsync(a => a.JobId == cmd.JobId.Value && a.UserId == cmd.UserId, ct);

      if (existingApp is null)
      {
        db.JobApplications.Add(new Domain.Entities.JobApplication
        {
          JobId  = cmd.JobId.Value,
          UserId = cmd.UserId,
          Status = Domain.Enums.ApplicationStatus.Optimized,
        });
      }
      else if (existingApp.Status == Domain.Enums.ApplicationStatus.Saved)
      {
        // Upgrade Saved → Optimized so it surfaces in the Applications page
        existingApp.Status    = Domain.Enums.ApplicationStatus.Optimized;
        existingApp.UpdatedAt = DateTime.UtcNow;
      }
      // Already Applied/Skipped/etc. — leave it untouched
    }

    await db.SaveChangesAsync(ct);

    return new OptimizeResumeResult(
        version.Id,
        formatted.ResumeText,
        matchAfter.MatchedSkills,
        matchAfter.MissingSkills,
        formatted.Suggestions,
        scoreBefore,
        scoreAfter,
        gapAssessment,
        jobInsights,
        coverageAfter,
        jobExtraction.ClassifiedSkills,
        optimizationAttempts);
  }

  // ── Uses SkillCoverageReport.Evidence directly — no re-scan needed ──
  private static List<GapAssessmentItem> BuildGapAssessment(
      SkillCoverageReport coverage,
      HashSet<string> requiredSkills,
      HashSet<string> niceSkills)
  {
    return coverage.SkillCoverage
      // Exclude soft skills / capabilities — these are not technical gaps the
      // candidate needs to address (interpersonal communication, time management, etc.)
      .Where(item => SkillCategoryGuesser.Guess(item.Skill) != SkillCategory.SoftSkill)
      .Select(item =>
    {
      var (gapLevel, yourProfile) = item.Coverage switch
      {
        "DIRECT"  => ("Strong",   item.Evidence.Length > 0 ? item.Evidence : "Found in your resume"),
        "PARTIAL" => ("Moderate", item.Evidence.Length > 0 ? item.Evidence : "Related experience — reframe to match"),
        _         => DetermineGap(item.Skill, requiredSkills, niceSkills)
      };

      return new GapAssessmentItem(item.Skill, yourProfile, gapLevel);
    }).ToList();
  }

  private static (string GapLevel, string YourProfile) DetermineGap(
      string skill,
      HashSet<string> requiredSkills,
      HashSet<string> niceSkills)
  {
    var isNiceOnly = niceSkills.Count > 0
        && niceSkills.Contains(skill)
        && (requiredSkills.Count == 0 || !requiredSkills.Contains(skill));

    return (isNiceOnly ? "Weak" : "Critical", "Not found in resume");
  }

  private static JobInsights BuildJobInsights(
      KeywordExtractionResult keywords,
      JobExtractionResult extraction) =>
    new JobInsights(
        extraction.AllSkills.Count > 0
            ? extraction.AllSkills
            : keywords.TechKeywords.Take(15).ToList(),
        extraction.SoftSkills,
        extraction.Responsibilities,
        keywords.ExperienceSignals.FirstOrDefault() ?? string.Empty,
        keywords.ExperienceSignals,
        extraction.DomainKeywords,
        extraction.SenioritySignals);

  private static List<string> ParseCsv(string? csv) =>
      string.IsNullOrWhiteSpace(csv)
          ? []
          : [..csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                  .Where(s => s.Length > 0)];
}
