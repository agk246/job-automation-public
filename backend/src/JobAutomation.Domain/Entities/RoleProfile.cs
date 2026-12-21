using JobAutomation.Domain.Common;

namespace JobAutomation.Domain.Entities;

/// <summary>
/// A role-specific optimization profile stored in the database.
///
/// Each profile defines which skills to prioritise and which power words
/// to weave into bullet points for a given target role.
///
/// Examples: "Backend.NET", "FullStack.NET.Angular", "Cloud.Azure"
/// </summary>
public class RoleProfile : BaseEntity
{
  /// <summary>
  /// Unique business key — used as the join key across the pipeline.
  /// Format: "Domain.Stack" e.g. "Backend.NET", "Cloud.Azure"
  /// </summary>
  public string RoleKey { get; set; } = string.Empty;

  /// <summary>Human-readable name shown in the UI.</summary>
  public string DisplayName { get; set; } = string.Empty;

  /// <summary>
  /// Comma-separated skill list stored as a single column.
  /// The service layer parses to/from List&lt;string&gt;.
  /// </summary>
  public string PrioritySkillsCsv { get; set; } = string.Empty;

  /// <summary>
  /// Comma-separated power/boost words stored as a single column.
  /// </summary>
  public string BoostWordsCsv { get; set; } = string.Empty;

  /// <summary>Soft-delete / deactivate without removing the row.</summary>
  public bool IsActive { get; set; } = true;

  /// <summary>Controls display order in role picker UI.</summary>
  public int DisplayOrder { get; set; }
}
