namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Target role types supported by the multi-role optimizer.
/// Used by RoleAnalyzer, ResumePromptBuilder, and MultiRoleOptimizeCommand.
/// </summary>
public enum ResumeRole
{
  Backend    = 1,
  FullStack  = 2,
  Frontend   = 3,
  CloudDevOps = 4,
  DataAnalyst = 5,
  DataEngineering = 6,
  AIML = 7,
  Mobile =8 ,
  QA
}

/// <summary>
/// A role recommendation produced by RoleAnalyzer — includes a 0–100
/// confidence score and the specific resume signals that drove it.
/// </summary>
public record RoleRecommendation(
    ResumeRole Role,
    string     DisplayName,
    string     RoleTag,          // short tag shown in UI, e.g. "Backend"
    int        Confidence,       // 0–100: how well the resume fits this role
    List<string> MatchingSignals);
