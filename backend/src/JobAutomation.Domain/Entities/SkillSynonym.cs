using JobAutomation.Domain.Common;

namespace JobAutomation.Domain.Entities;

/// <summary>
/// Maps a raw skill name (as it appears in JDs) to a canonical display form.
/// Seeded with known synonyms; extended automatically as new variants are observed.
///
/// Source values:
///   "seeded" — pre-loaded from the hard-coded synonym list
///   "auto"   — detected by the pipeline (version stripping, casing variants)
///   "manual" — added via admin / API
/// </summary>
public class SkillSynonym : BaseEntity
{
  /// <summary>Raw form as seen in job descriptions, e.g. ".NET Core", "reactjs", "Spring Boot 3"</summary>
  public string RawForm { get; set; } = string.Empty;

  /// <summary>Canonical display name to normalise to, e.g. ".NET", "React", "Spring Boot"</summary>
  public string CanonicalForm { get; set; } = string.Empty;

  /// <summary>How this mapping was created: seeded | auto | manual</summary>
  public string Source { get; set; } = "seeded";

  /// <summary>How many times this raw form was encountered in extracted skills.</summary>
  public int SeenCount { get; set; } = 1;

  /// <summary>
  /// Skill category inherited from the canonical form (Language, Framework, Database …).
  /// Null until the consolidation job or optimization pipeline assigns it.
  /// </summary>
  public string? Category { get; set; }
}
