namespace JobAutomation.Application.Common.Interfaces;

/// <summary>
/// DB-backed transferability map (JobSkill → known resume equivalents).
/// Replaces the static TransferabilityMap for runtime matching.
/// Cached in memory for 10 minutes.
/// </summary>
public interface ISkillEquivalenceRepository
{
  /// <summary>
  /// Returns the full equivalence map keyed by job skill (OrdinalIgnoreCase).
  /// Values are arrays of resume terms that earn a PARTIAL match.
  /// </summary>
  Task<Dictionary<string, string[]>> GetMapAsync(CancellationToken ct = default);

  /// <summary>
  /// Adds a new equivalence pair.  No-op if already present.
  /// </summary>
  Task AddEquivalentAsync(
      string jobSkill,
      string resumeEquivalent,
      string source = "auto",
      CancellationToken ct = default);

  /// <summary>Forces next GetMapAsync() to reload from DB.</summary>
  void InvalidateCache();
}
