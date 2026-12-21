using JobAutomation.Domain.Common;
using JobAutomation.Domain.Enums;

namespace JobAutomation.Domain.Entities;

public class Job : BaseEntity
{
  public string Title { get; set; } = string.Empty;
  public string Company { get; set; } = string.Empty;
  public string Location { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;        // Full job description text
  public string? RolesAndResponsibilities { get; set; }           // Extracted responsibilities section
  public string? RequiredSkills { get; set; }                     // Extracted requirements/qualifications
  public string? NiceToHaveSkills { get; set; }                   // Preferred/nice-to-have section
  public string? Benefits { get; set; }                           // Benefits section
  public string? SeniorityLevel { get; set; }                     // Entry, Mid, Senior, Lead, etc.
  public string? EmploymentType { get; set; }                     // Full-time, Part-time, Contract, etc.
  public string? PostedDate { get; set; }                         // When the job was posted (text)
  public int? ApplicantCount { get; set; }                        // Number of applicants
  public string? CompanyIndustry { get; set; }                    // Industry from job criteria
  public string? Salary { get; set; }
  public JobType JobType { get; set; }
  public string Url { get; set; } = string.Empty;
  public string Source { get; set; } = string.Empty;
  public string Tags { get; set; } = string.Empty;
  public bool IsApplied { get; set; }
  public bool EasyApply { get; set; }
  public int? MatchScore { get; set; }

  // Navigation
  public ICollection<JobApplication> Applications { get; set; } = [];
}
