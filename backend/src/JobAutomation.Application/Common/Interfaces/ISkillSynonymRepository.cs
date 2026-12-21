namespace JobAutomation.Application.Common.Interfaces;

/// <summary>
/// Manages the skill synonym map backed by the SkillSynonyms table.
///
/// GetMapAsync()       — full raw→canonical dictionary (cached in memory)
/// RecordVariantAsync() — upsert a new or existing synonym; increments SeenCount
/// InvalidateCache()   — forces next GetMapAsync() to reload from DB
/// </summary>
public interface ISkillSynonymRepository
{
  /// <summary>Returns the full synonym map (cached, reloads every 10 minutes).</summary>
  Task<Dictionary<string, string>> GetMapAsync(CancellationToken ct = default);

  /// <summary>
  /// Upserts a raw→canonical mapping.
  /// If the raw form already exists, SeenCount is incremented.
  /// source: "auto" for pipeline-detected, "manual" for admin-added.
  /// </summary>
  Task RecordVariantAsync(string rawForm, string canonicalForm, string source = "auto", CancellationToken ct = default);

  /// <summary>Forces the in-memory cache to reload on the next GetMapAsync call.</summary>
  void InvalidateCache();

  /// <summary>
  /// Returns auto-detected synonyms that have not yet been assigned a category.
  /// Used by the consolidation job to batch-classify and fill the gap.
  /// </summary>
  Task<List<(string RawForm, string CanonicalForm)>> GetUncategorizedVariantsAsync(
      int limit = 100, CancellationToken ct = default);

  /// <summary>
  /// Sets Category on every synonym row whose CanonicalForm matches,
  /// so all raw variants of a skill share the same category.
  /// </summary>
  Task PropagateCanonicalCategoryAsync(
      string canonicalForm, string category, CancellationToken ct = default);
}
