using JobAutomation.Domain.Common;
using JobAutomation.Domain.Enums;

namespace JobAutomation.Domain.Entities;

public class JobApplication : BaseEntity
{
  public Guid JobId { get; set; }
  public string UserId { get; set; } = string.Empty;
  public ApplicationStatus Status { get; set; } = ApplicationStatus.Saved;
  public string? Notes { get; set; }
  public string? ResumeVersion { get; set; }
  public string? CoverLetter { get; set; }            // AI-generated
  public DateTime? AppliedAt { get; set; }
  public DateTime? NextFollowUpAt { get; set; }

  // Navigation
  public Job Job { get; set; } = null!;
  public AppUser User { get; set; } = null!;
}
