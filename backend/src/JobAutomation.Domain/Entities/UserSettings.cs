namespace JobAutomation.Domain.Entities;

public class UserSettings
{
  public string UserId { get; set; } = string.Empty;
  public string? Name { get; set; }
  public string? Email { get; set; }
  public string? Phone { get; set; }
  public int? YearsOfExperience { get; set; }
  public decimal? DesiredSalary { get; set; }
  public string? WorkAuthorization { get; set; }
  public bool WillingToRelocate { get; set; }
  public string? LinkedInCookie { get; set; }

  // ── Job Platform Credentials ─────────────────────────────────────────────────
  public string? DiceCookie { get; set; }
  public string? NaukriEmail { get; set; }
  public string? NaukriPassword { get; set; }
  public string? IndeedCookie { get; set; }

  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

  // ── Resume Skill Profile ─────────────────────────────────────────────────────
  /// <summary>Comma-separated skills the candidate always wants showcased prominently.</summary>
  public string? PrimarySkillsCsv { get; set; }

  /// <summary>Comma-separated supporting/secondary skills to include in the Skills section.</summary>
  public string? SecondarySkillsCsv { get; set; }

  /// <summary>Preferred job title override (e.g. "Senior Java Backend Engineer").</summary>
  public string? PreferredJobTitle { get; set; }

  // ── Saved job search preferences ────────────────────────────────────────────
  public string? SearchKeywords { get; set; }
  public string? SearchLocation { get; set; }
  public string? SearchExperienceLevel { get; set; }
  public string? SearchDatePosted { get; set; }
  public int SearchMaxResults { get; set; } = 25;
  public string? SearchBlacklist { get; set; }
  public bool SearchRemoteOnly { get; set; }
}
