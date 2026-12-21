using JobAutomation.Domain.Common;

namespace JobAutomation.Domain.Entities;

/// <summary>
/// A skill term observed in a job description or resume during optimization.
/// Accumulated across optimizations to build a market-aware skill intelligence layer.
///
/// FrequencyCount  — how many times this skill appeared in JDs / resumes
/// GapCount        — how many times this skill was a GAP during optimization
/// MatchCount      — how many times this skill was a DIRECT or PARTIAL match
///
/// High GapCount + high FrequencyCount → candidate consistently lacks a market-demanded skill.
/// High MatchCount → candidate is strong in this area.
/// </summary>
public class DiscoveredSkill : BaseEntity
{
  /// <summary>Original casing as it appeared in the source text.</summary>
  public string Skill { get; set; } = string.Empty;

  /// <summary>Lowercased, trimmed — used for upsert deduplication.</summary>
  public string NormalizedSkill { get; set; } = string.Empty;

  /// <summary>SkillCategory enum name (Language, Framework, Cloud, etc.)</summary>
  public string? Category { get; set; }

  /// <summary>Role domain where this skill was observed: Backend | Frontend | DataAnalyst | DevOps | General</summary>
  public string JobDomain { get; set; } = "General";

  /// <summary>Where the skill was first discovered: JobDescription | Resume</summary>
  public string Source { get; set; } = "JobDescription";

  /// <summary>Total number of times this skill appeared in any JD or resume.</summary>
  public int FrequencyCount { get; set; } = 1;

  /// <summary>Times this skill was a GAP (not in resume) during optimization.</summary>
  public int GapCount { get; set; } = 0;

  /// <summary>Times this skill was DIRECT or PARTIAL during optimization.</summary>
  public int MatchCount { get; set; } = 0;

  /// <summary>Last time this skill was observed — used for decay / staleness checks.</summary>
  public DateTime LastSeenAt { get; set; } = DateTime.UtcNow;

  /// <summary>
  /// True when this skill should always survive the SKILLS section filter regardless
  /// of gap status (e.g. SQL, Docker, Git — universal engineering foundations).
  /// </summary>
  public bool IsFoundation { get; set; } = false;

  /// <summary>
  /// True when this skill is complementary to backend roles
  /// (e.g. React, Angular, Node.js) and should be kept even when not in the JD.
  /// </summary>
  public bool IsComplementary { get; set; } = false;

  /// <summary>True when the category was verified by AI (UpdateCategoriesAsync). False = heuristic only.</summary>
  public bool IsAiVerified { get; set; } = false;
}
