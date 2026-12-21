using JobAutomation.Domain.Common;

namespace JobAutomation.Domain.Entities;

/// <summary>
/// A transferable-skill equivalence: when a job requires <see cref="JobSkill"/>,
/// a resume that contains <see cref="ResumeEquivalent"/> earns a PARTIAL match.
///
/// Seeded from TransferabilityMap on first migration.
/// New equivalences can be added via admin tooling or auto-discovered over time.
/// </summary>
public class SkillEquivalence : BaseEntity
{
  /// <summary>Normalised job-required skill (OrdinalIgnoreCase key).</summary>
  public string JobSkill { get; set; } = string.Empty;

  /// <summary>Resume term that counts as a PARTIAL equivalent.</summary>
  public string ResumeEquivalent { get; set; } = string.Empty;

  /// <summary>"seeded" | "auto" | "manual"</summary>
  public string Source { get; set; } = "seeded";
}
