using JobAutomation.Domain.Common;

namespace JobAutomation.Domain.Entities;

public class ResumeVersion : BaseEntity
{
  public string UserId { get; set; } = string.Empty;

  // The job this resume was tailored for (optional — can optimize without applying)
  public Guid? JobId { get; set; }

  public string JobTitle { get; set; } = string.Empty;
  public string Company { get; set; } = string.Empty;

  // Inputs
  public string OriginalResume { get; set; } = string.Empty;
  public string JobDescription { get; set; } = string.Empty;

  // Pipeline outputs
  public string ExtractedKeywords { get; set; } = string.Empty;  // JSON array
  public string MatchedSkills { get; set; } = string.Empty;      // JSON array
  public string MissingSkills { get; set; } = string.Empty;      // JSON array
  public int MatchScoreBefore { get; set; }
  public int MatchScoreAfter { get; set; }

  // Final output
  public string TailoredResume { get; set; } = string.Empty;
  public string Suggestions { get; set; } = string.Empty;        // bullet list

  // Navigation
  public Job? Job { get; set; }
}
