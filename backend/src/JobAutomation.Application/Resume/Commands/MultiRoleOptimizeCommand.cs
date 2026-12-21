using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Resume.Pipeline;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static JobAutomation.Application.Resume.Pipeline.ResumeFormatter;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace JobAutomation.Application.Resume.Commands;

// ── Command ───────────────────────────────────────────────────────────────

public record MultiRoleOptimizeCommand(
    string  UserId,
    string  ResumeText,
    Guid?   JobId      = null,
    string? RawJobText = null,
    int     TopN       = 3        // how many role variants to generate
) : IRequest<MultiRoleOptimizeResult>;

// ── Result types ─────────────────────────────────────────────────────────

public record RoleVariantResult(
    string       RoleName,        // "Backend" | "FullStack" | "CloudDevOps" etc.
    string       DisplayName,     // "Backend Engineer", "Full Stack Developer" etc.
    string       TailoredResume,
    int          AtsScore,
    int          Confidence,      // how well the master resume fits this role (0–100)
    List<string> KeyStrengths,    // top direct-match skills for this role
    List<string> Suggestions);

public record MultiRoleOptimizeResult(
    List<RoleVariantResult> Variants,   // ordered by ATS score descending
    string                  BestRole,
    int                     BestScore);

// ── Handler ───────────────────────────────────────────────────────────────

public class MultiRoleOptimizeCommandHandler(IAppDbContext db, IAIService ai)
    : IRequestHandler<MultiRoleOptimizeCommand, MultiRoleOptimizeResult>
{
  public async Task<MultiRoleOptimizeResult> Handle(
      MultiRoleOptimizeCommand cmd, CancellationToken ct)
  {
    // ── Step 1: Resolve JobContext ──────────────────────────────────────
    JobContext? providedCtx = null;

    if (cmd.JobId.HasValue)
    {
      var job = await db.Jobs.FirstOrDefaultAsync(j => j.Id == cmd.JobId.Value, ct);
      if (job is not null) providedCtx = JobContext.FromJob(job);
    }
    else if (!string.IsNullOrWhiteSpace(cmd.RawJobText))
    {
      providedCtx = JobContext.FromRawText(cmd.RawJobText);
    }

    // ── Step 2: Detect top-N roles from the master resume ───────────────
    var recommendations = RoleAnalyzer.TopRoles(cmd.ResumeText, cmd.TopN);

    // ── Step 3: Shared keyword extraction (once, reused across roles) ───
    var keywords    = ResumeKeywordExtractor.Extract(
        providedCtx ?? JobContext.FromRawText(string.Empty));
    var matchBefore = ResumeSkillMatcher.Match(keywords, cmd.ResumeText);

    // ── Step 4: Run all role variants in parallel ────────────────────────
    var variantTasks = recommendations.Select(rec =>
        OptimizeForRole(rec, cmd.ResumeText, providedCtx, matchBefore, ai, ct));

    var variants = await Task.WhenAll(variantTasks);

    // ── Step 5: Sort by ATS score, return best ───────────────────────────
    var sorted = variants
        .OrderByDescending(v => v.AtsScore)
        .ToList();

    var best = sorted[0];

    return new MultiRoleOptimizeResult(sorted, best.RoleName, best.AtsScore);
  }

  // ── Per-role optimization ─────────────────────────────────────────────

  private static async Task<RoleVariantResult> OptimizeForRole(
      RoleRecommendation  rec,
      string              masterResume,
      JobContext?         providedCtx,
      SkillMatchResult    matchBefore,
      IAIService          ai,
      CancellationToken   ct)
  {
    // Use provided job context if available; otherwise use role-specific synthetic JD
    var jobCtx = providedCtx
        ?? JobContext.FromRawText(RoleAnalyzer.SyntheticJobDescriptions[rec.Role]);

    // Extract skills from this job context
    JobExtractionResult jobExtraction;
    try
    {
      jobExtraction = await ai.ExtractJobAsync(jobCtx.CombinedText, ct);
      if (jobExtraction.AllSkills.Count == 0)
        jobExtraction = SeedFromKeywords(jobCtx);
    }
    catch
    {
      jobExtraction = SeedFromKeywords(jobCtx);
    }

    // Build coverage against the master resume
    var coverageReport = ResumeSkillMapper.Map(jobExtraction, masterResume);
    var coverage       = new SkillCoverageResult(
        coverageReport.Direct, coverageReport.Partial, coverageReport.Gaps);

    var jobAnalysis = new JobAnalysis(
        jobExtraction.TechnicalSkills, jobExtraction.SoftSkills,
        jobExtraction.Responsibilities, string.Empty, string.Empty);

    // Build role-specific prompt (one attempt — parallel across all roles)
    var prompt   = ResumePromptBuilder.BuildForRole(jobCtx, masterResume, coverage, jobAnalysis, rec.Role);
    var aiOutput = await ai.OptimizeResumeAsync(prompt.SystemPrompt, prompt.UserPrompt, ct);

    if (string.IsNullOrWhiteSpace(aiOutput))
    {
      return new RoleVariantResult(
          rec.RoleTag, rec.DisplayName, masterResume,
          0, rec.Confidence, [], ["AI optimization returned empty."]);
    }

    var formatted     = ResumeFormatter.Format(aiOutput, matchBefore);
    var humanizedText = ResumeHumanizer.Process(formatted.ResumeText);
    var coverageAfter = ResumeSkillMapper.Map(jobExtraction, formatted.ResumeText);
    var atsScore      = ResumeOptimizationTrainer.ComputeScore(coverageAfter);
   

    return new RoleVariantResult(
        rec.RoleTag,
        rec.DisplayName,
        formatted.ResumeText,
        atsScore,
        rec.Confidence,
        coverageAfter.Direct.Take(5).ToList(),
        formatted.Suggestions);
  }

  private static JobExtractionResult SeedFromKeywords(JobContext ctx)
  {
    var kw = ResumeKeywordExtractor.Extract(ctx);
    return new  JobExtractionResult(
    kw.TechKeywords,     // TechnicalSkills
    [],                        // Tools
    kw.SoftKeywords,     // SoftSkills
    [],                        // Responsibilities
    [],                        // ClassifiedSkills
    [],                        // DomainKeywords
    [],                        // SenioritySignals
    []                         // RequiredRoles
);
  }
}
