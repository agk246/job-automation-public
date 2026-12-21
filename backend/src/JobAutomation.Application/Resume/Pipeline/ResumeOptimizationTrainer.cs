using JobAutomation.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Iterative optimization trainer.
///
/// Runs up to 3 prompt strategy variations against the AI and returns
/// the highest-scoring result. Stops early when score ≥ 90.
///
/// Strategy ladder:
///   Attempt 1 — Balanced       : standard optimized prompt + domain memory injection
///   Attempt 2 — KeywordFocused : adds keyword-density booster
///   Attempt 3 — SkillEmphasis  : lead bullets + summary with top direct skills
///
/// Scoring formula:
///   score = (direct×1.0 + transferable×0.6 + complementary×0.3) / total × 100
///
/// Self-improvement via ISkillLearningRepository:
///   — Persistent gap skills from previous runs are injected into Attempt 2+
///   — Frequent domain skills augment the coverage context before each attempt
/// </summary>
public static class ResumeOptimizationTrainer
{
  public const int TargetScore    = 85;
  public const int EarlyStopScore = 90;
  public const int MaxAttempts    = 3;

  // ── Main training loop ─────────────────────────────────────────────────

  /// <summary>
  /// Runs the iterative training loop for a standard (bullet-style) resume.
  /// Project-based resumes use the two-phase pipeline and are scored separately.
  /// </summary>
  public static async Task<TrainingResult> TrainAsync(
      JobContext               job,
      string                   resumeText,
      SkillCoverageResult      coverage,
      JobAnalysis?             jobAnalysis,
      JobExtractionResult      jobExtraction,
      SkillMatchResult         matchBefore,
      IAIService               ai,
      CancellationToken        ct,
      ISkillLearningRepository?              skillRepo = null,
      UserSkillProfile?                      userProfile = null,
      ResumeMetadata?                        resumeMetadata = null,
      SkillFlagsConfig?                      skillFlags = null,
      Dictionary<string, string[]>?          dbEquivalences = null,
      ILogger?                               logger = null,
      IReadOnlyDictionary<string, string>?   dbCategories = null,
      HashSet<string>?                       domainSkills = null,
      IEmbeddingCacheRepository?             embeddingCache = null,
      string                                 embeddingModel = "text-embedding-ada-002")
  {
    var jobDomain = DetectDomain(job);

    // Load persistent gap skills from previous optimizations for this domain.
    // These are injected into later attempts to boost coverage of historically weak areas.
    List<string> persistentGaps = [];
    if (skillRepo is not null)
    {
      var gapRecords = await skillRepo.GetPersistentGapSkillsAsync(jobDomain, minGapCount: 2, ct);
      persistentGaps = gapRecords.Select(d => d.Skill).ToList();
    }

    TrainingResult? best = null;

    // ── Semantic upgrade pass: re-evaluate GAP skills via embeddings ───────
    // Runs before the training loop so upgraded skills are reflected in every
    // attempt's coverage and prompt. Requires both AI and the embedding cache.
    if (embeddingCache is not null && coverage.Gaps.Count > 0)
    {
      try
      {
        var semanticUpgrades = await SemanticSkillMatcher.MatchAsync(
            coverage.Gaps, resumeText, ai, embeddingCache, embeddingModel, ct);

        if (semanticUpgrades.Count > 0)
        {
          var upgradedDirect  = semanticUpgrades.Where(u => u.UpgradedCoverage == "DIRECT") .Select(u => u.Skill).ToList();
          var upgradedPartial = semanticUpgrades.Where(u => u.UpgradedCoverage == "PARTIAL").Select(u => u.Skill).ToList();
          var upgradedSet     = new HashSet<string>(semanticUpgrades.Select(u => u.Skill), StringComparer.OrdinalIgnoreCase);

          coverage = new SkillCoverageResult(
              [..coverage.Direct,  ..upgradedDirect],
              [..coverage.Partial, ..upgradedPartial],
              coverage.Gaps.Where(g => !upgradedSet.Contains(g)).ToList());

          logger?.LogInformation(
              "[Trainer] Semantic upgrade: {Total} GAP skills upgraded ({Direct} DIRECT, {Partial} PARTIAL)",
              semanticUpgrades.Count, upgradedDirect.Count, upgradedPartial.Count);
        }
      }
      catch (Exception ex)
      {
        logger?.LogWarning(ex, "[Trainer] Semantic upgrade pass failed — continuing without it");
      }
    }

    for (var attempt = 1; attempt <= MaxAttempts; attempt++)
    {
      // From Attempt 2 onward, augment coverage with persistent gap skills so the
      // prompt builder can address skills that have consistently failed to match.
      var augmentedCoverage = attempt >= 2 && persistentGaps.Count > 0
          ? AugmentCoverageWithPersistentGaps(coverage, persistentGaps)
          : coverage;

      var strategy = (PromptStrategy)attempt;
      var prompt   = ResumePromptBuilder.BuildVariant(job, resumeText, augmentedCoverage, jobAnalysis, strategy, userProfile, resumeMetadata);

      logger?.LogInformation("[Trainer] Attempt {Attempt} ({Strategy}) | SystemPrompt={SystemLen}c UserPrompt={UserLen}c | Direct={Direct} Partial={Partial} Gaps={Gaps}",
          attempt, strategy, prompt.SystemPrompt.Length, prompt.UserPrompt.Length,
          augmentedCoverage.Direct.Count, augmentedCoverage.Partial.Count, augmentedCoverage.Gaps.Count);

      string aiOutput;
      try
      {
        aiOutput = await ai.OptimizeResumeAsync(prompt.SystemPrompt, prompt.UserPrompt, ct);
      }
      catch (Exception ex) when (IsPermanentAiError(ex))
      {
        logger?.LogError(ex,
            "[Trainer] Attempt {Attempt}: permanent AI error — aborting all retries",
            attempt);
        break;
      }

      if (string.IsNullOrWhiteSpace(aiOutput))
      {
        logger?.LogWarning("[Trainer] Attempt {Attempt}: AI returned EMPTY output — skipping", attempt);
        continue;
      }

      logger?.LogInformation("[Trainer] Attempt {Attempt}: AI returned {Length} chars", attempt, aiOutput.Length);
      logger?.LogDebug("[Pipeline-{Attempt}] 0-AI-RAW:\n{Text}", attempt, aiOutput);

      var formatted = ResumeFormatter.Format(aiOutput, matchBefore, skillFlags);
      logger?.LogDebug("[Pipeline-{Attempt}] 1-ResumeFormatter ({Length} chars):\n{Text}",
          attempt, formatted.ResumeText.Length, formatted.ResumeText);

      // Normalise skill group membership using DB-cached categories as first-source,
      // falling back to keyword guesser for skills not yet in the DB.
      var normalizedText = SkillSectionNormalizer.Normalize(formatted.ResumeText, dbCategories);
      if (!ReferenceEquals(normalizedText, formatted.ResumeText))
        formatted = formatted with { ResumeText = normalizedText };
      logger?.LogDebug("[Pipeline-{Attempt}] 2-SkillSectionNormalizer ({Length} chars):\n{Text}",
          attempt, formatted.ResumeText.Length, formatted.ResumeText);

      // Post-processing pass 1: inject eligible existing skills still missing after AI rewrote them.
      // "Eligible" = DIRECT or PARTIAL — skills the candidate genuinely has.
      var eligibleSkills = coverage.Direct.Concat(coverage.Partial).ToList();
      var enrichedText   = ResumeSkillSectionEnricher.Enrich(formatted.ResumeText, eligibleSkills);
      if (!ReferenceEquals(enrichedText, formatted.ResumeText))
        formatted = formatted with { ResumeText = enrichedText };
      logger?.LogDebug("[Pipeline-{Attempt}] 3-SkillSectionEnricher ({Length} chars):\n{Text}",
          attempt, formatted.ResumeText.Length, formatted.ResumeText);

      // Post-processing pass 2: inject GAP skills into SKILLS section and add honest
      // bridging bullets to EXPERIENCE entries so every role shows awareness of the required tech.
      var gapText = ResumeGapInjector.Inject(formatted.ResumeText, coverage.Gaps, resumeMetadata);
      if (!ReferenceEquals(gapText, formatted.ResumeText))
        formatted = formatted with { ResumeText = gapText };
      logger?.LogDebug("[Pipeline-{Attempt}] 4-ResumeGapInjector ({Length} chars):\n{Text}",
          attempt, formatted.ResumeText.Length, formatted.ResumeText);

      var coverageAfter = ResumeSkillMapper.Map(jobExtraction, formatted.ResumeText, dbEquivalences);
      var score         = ComputeScore(coverageAfter);

      var result = new TrainingResult(
          formatted.ResumeText,
          formatted.Suggestions,
          coverageAfter,
          score,
          attempt,
          strategy);

      if (best is null || score > best.Score)
        best = result;

      logger?.LogInformation("[Trainer] Attempt {Attempt} score={Score} | After: Direct={Direct} Partial={Partial} Gaps={Gaps}",
          attempt, score, coverageAfter.Direct.Count, coverageAfter.Partial.Count, coverageAfter.Gaps.Count);

      if (score >= EarlyStopScore)
      {
        logger?.LogInformation("[Trainer] Score {Score} >= {Target} — stopping early", score, EarlyStopScore);
        break;
      }
    }

    if (best is null)
      logger?.LogWarning("[Trainer] ALL {MaxAttempts} ATTEMPTS FAILED — returning original resume with score 0", MaxAttempts);

    return best ?? new TrainingResult(
        resumeText,
        [],
        new SkillCoverageReport([]),
        0,
        0,
        PromptStrategy.Balanced);
  }

  // ── Domain detection ───────────────────────────────────────────────────

  /// <summary>Maps a JobContext to the skill domain used for repo queries.</summary>
  public static string DetectDomain(JobContext job)
  {
    var text = (job.Title + " " + job.Description).ToLowerInvariant();
    if (text.ContainsAny("data engineer", "data analyst", "power bi", "tableau", "etl", "databricks", "spark"))
      return "DataAnalyst";
    if (text.ContainsAny("frontend", "front-end", "react developer", "angular developer", "ui developer"))
      return "Frontend";
    if (text.ContainsAny("devops", "cloud engineer", "aws engineer", "azure engineer", "kubernetes", "terraform"))
      return "DevOps";
    return "Backend";
  }

  // ── Coverage augmentation ──────────────────────────────────────────────

  /// <summary>
  /// Merges historically persistent gap skills into the current run's gap list
  /// so they appear in the prompt even if the AI didn't extract them this time.
  /// Does not duplicate skills already in direct/partial lists.
  /// </summary>
  private static SkillCoverageResult AugmentCoverageWithPersistentGaps(
      SkillCoverageResult current,
      List<string>        persistentGaps)
  {
    var existingSkills = current.Direct
        .Concat(current.Partial)
        .Concat(current.Gaps)
        .ToHashSet(StringComparer.OrdinalIgnoreCase);

    var additionalGaps = persistentGaps
        .Where(g => !existingSkills.Contains(g))
        .ToList();

    if (additionalGaps.Count == 0) return current;

    return new SkillCoverageResult(
        current.Direct,
        current.Partial,
        [..current.Gaps, ..additionalGaps]);
  }

  // ── Scoring formula ────────────────────────────────────────────────────

  /// <summary>
  /// Weighted ATS match score:
  ///   DIRECT        × 1.0
  ///   PARTIAL       × 0.6  (transferable — up from 0.5 in v1)
  ///   COMPLEMENTARY × 0.3  (foundation/engineering GAP — new in v2)
  /// </summary>
  public static int ComputeScore(SkillCoverageReport coverage)
  {
    var total = coverage.SkillCoverage.Count;
    if (total == 0) return 0;

    var complementaryCount = coverage.Gaps.Count(IsComplementaryGap);

    var weighted =
        coverage.Direct.Count  * 1.0 +
        coverage.Partial.Count * 0.6 +
        complementaryCount     * 0.3;

    return (int)Math.Round(weighted / total * 100);
  }

  // ── Complementary-gap classifier ───────────────────────────────────────

  private static readonly HashSet<string> FoundationSkills =
      new(StringComparer.OrdinalIgnoreCase)
      {
        // Universal foundations — any tech role can claim these
        "sql", "javascript", "typescript", "html", "css", "rest", "api",
        "rest api", "web api", "microservices", "docker", "kubernetes",
        "git", "linux", "json", "xml", "cloud", "ci/cd",
        "http", "grpc", "graphql", "caching", "oauth", "oauth2", "oauth 2.0", "jwt",
        "agile", "scrum", "unit testing", "api design", "mvc", "orm",
        "logging", "monitoring", "debugging", "code review",
        // Identity & Security - enterprise foundations
        "sso", "saml", "saml 2.0", "openid", "oidc", "openid connect",
        "authentication", "authorization", "identity", "encryption", "https", "tls",
      };

  private static readonly HashSet<string> ComplementarySkills =
      new(StringComparer.OrdinalIgnoreCase)
      {
        // Frontend / UI
        "react", "angular", "vue", "svelte", "redux", "bootstrap",
        "material ui", "tailwind", "node.js", "express", "graphql", "rxjs",
        // Java ecosystem
        "spring boot", "hibernate", "maven", "gradle", "quarkus",
        // Infrastructure / DevOps
        "terraform", "ansible", "helm", "argocd", "prometheus", "grafana",
        "datadog", "opentelemetry", "elk", "splunk",
        // Data / AI
        "pandas", "numpy", "scikit-learn", "pytorch", "tensorflow",
        "spark", "airflow", "databricks", "kafka",
        // Messaging / Caching
        "rabbitmq", "redis", "mongodb", "elasticsearch",
        // Testing
        "junit", "pytest", "jest", "cypress", "playwright", "xunit", "nunit",
        // Security & Identity - enterprise tools
        "okta", "azure ad", "keycloak", "auth0", "identity server",
        "vault", "snyk", "active directory", "entra",
      };

  /// <summary>
  /// Returns true when a GAP skill is a foundation or complementary
  /// engineering tool — these earn 0.3 in the scoring formula rather than 0.
  /// </summary>
  private static bool IsComplementaryGap(string skill)
  {
    var lower = skill.ToLowerInvariant();
    return FoundationSkills.Any(f => lower.Contains(f))
        || ComplementarySkills.Any(c => lower.Contains(c));
  }

  // ── Permanent-error detector ───────────────────────────────────────────

  /// <summary>
  /// Returns true for HTTP errors that will never succeed on retry:
  ///   401 Unauthorized  — wrong or expired API key / missing scope
  ///   403 Forbidden     — model not available on this plan / project
  /// Transient errors (429, 5xx, network timeouts) return false so the
  /// loop can continue to the next attempt.
  /// </summary>
  private static bool IsPermanentAiError(Exception ex)
  {
    // Walk inner exceptions — SK wraps HTTP errors inside AggregateException
    // or inside its own HttpOperationException hierarchy.
    var current = ex;
    while (current is not null)
    {
      if (current is { } httpEx)
      {
        var msg = httpEx.Message;
        if (msg.Contains("401") || msg.Contains("Unauthorized") ||
            msg.Contains("403") || msg.Contains("Forbidden")    ||
            msg.Contains("missing_scope") || msg.Contains("invalid_api_key"))
          return true;
      }
      current = current.InnerException;
    }
    return false;
  }
}

// ── Supporting types ──────────────────────────────────────────────────────

public enum PromptStrategy
{
  Balanced       = 1,  // standard ATS optimization
  KeywordFocused = 2,  // boost keyword density for each required skill
  SkillEmphasis  = 3,  // lead bullets with direct matches; front-load summary
}

/// <summary>Best result returned by the training loop.</summary>
public record TrainingResult(
    string              ResumeText,
    List<string>        Suggestions,
    SkillCoverageReport Coverage,
    int                 Score,
    int                 AttemptNumber,
    PromptStrategy      Strategy);
