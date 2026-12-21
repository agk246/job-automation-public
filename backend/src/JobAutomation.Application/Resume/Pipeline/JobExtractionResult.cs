namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Skill classification categories.
/// Matches the categories defined in the ClassifySkillsAsync prompt.
/// </summary>
public enum SkillCategory
{
  Language,
  Framework,
  Database,
  Cloud,
  DevOps,
  AI,
  DataEngineering,
  Automation,
  Security,
  Tool,
  Testing,
  Architecture,
  Messaging,
  OperatingSystem,
  SoftSkill,
  Other,
}

/// <summary>A skill with its classified category.</summary>
public record ClassifiedSkill(string Skill, SkillCategory Category);

/// <summary>
/// Step 1 output — structured AI extraction of job description requirements.
/// Produced by IAIService.ExtractJobAsync. Feeds directly into Step 2 (ResumeSkillMapper).
/// </summary>
public record JobExtractionResult(
    List<string> TechnicalSkills,
    List<string> Tools,
    List<string> SoftSkills,
    List<string> Responsibilities,
    List<ClassifiedSkill> ClassifiedSkills,
    List<string> DomainKeywords,
    List<string> SenioritySignals,
    List<string> RequiredRoles)       // Job titles / role names the JD is hiring for
{
  public static JobExtractionResult Empty =>
    new([], [], [], [], [], [], [], []);

  /// <summary>Combined tech skills + tools for unified skill mapping.</summary>
  public List<string> AllSkills =>
    [.. TechnicalSkills, .. Tools];
}
