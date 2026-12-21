using Microsoft.AspNetCore.Identity;

namespace JobAutomation.Domain.Entities;

public class AppUser : IdentityUser
{
  public string FirstName { get; set; } = string.Empty;
  public string LastName { get; set; } = string.Empty;
  public string? ResumeText { get; set; }     // Parsed resume for AI matching
  public string? ResumeFileName { get; set; }
  public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

  // Navigation
  public ICollection<JobApplication> Applications { get; set; } = [];
}
