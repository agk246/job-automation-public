using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace JobAutomation.Infrastructure.Persistence.Repositories;

/// <summary>
/// DB-backed synonym map with a 10-minute in-memory cache.
/// Registered as Singleton — uses IDbContextFactory to create short-lived DbContexts per DB call.
/// Thread-safe via SemaphoreSlim — concurrent requests share one reload.
/// </summary>
public class SkillSynonymRepository(
    IDbContextFactory<AppDbContext> dbFactory,
    ILogger<SkillSynonymRepository> logger) : ISkillSynonymRepository
{
  private Dictionary<string, string>? _cache;
  private DateTime                    _cacheExpiry = DateTime.MinValue;
  private readonly SemaphoreSlim      _lock = new(1, 1);
  private static readonly TimeSpan    CacheTtl = TimeSpan.FromMinutes(10);

  public async Task<Dictionary<string, string>> GetMapAsync(CancellationToken ct = default)
  {
    if (_cache is not null && DateTime.UtcNow < _cacheExpiry)
      return _cache;

    await _lock.WaitAsync(ct);
    try
    {
      // Double-check after acquiring lock
      if (_cache is not null && DateTime.UtcNow < _cacheExpiry)
        return _cache;

      await using var db = await dbFactory.CreateDbContextAsync(ct);
      var rows = await db.SkillSynonyms
          .AsNoTracking()
          .Select(s => new { s.RawForm, s.CanonicalForm })
          .ToListAsync(ct);

      // GroupBy handles duplicate RawForm rows (case-insensitive) that can arise when
      // seeded rows (lowercase) and auto-recorded rows (original casing) coexist in the DB.
      // We keep the first occurrence; seeded rows sort to the top via Id prefix ordering.
      _cache = rows
          .GroupBy(r => r.RawForm, StringComparer.OrdinalIgnoreCase)
          .ToDictionary(
              g => g.First().RawForm,
              g => g.First().CanonicalForm,
              StringComparer.OrdinalIgnoreCase);

      _cacheExpiry = DateTime.UtcNow.Add(CacheTtl);
      logger.LogDebug("SkillSynonym cache loaded: {Count} entries", _cache.Count);
      return _cache;
    }
    finally { _lock.Release(); }
  }

  public async Task RecordVariantAsync(
      string rawForm, string canonicalForm, string source = "auto", CancellationToken ct = default)
  {
    if (string.IsNullOrWhiteSpace(rawForm) || string.IsNullOrWhiteSpace(canonicalForm)) return;
    if (rawForm.Equals(canonicalForm, StringComparison.OrdinalIgnoreCase)) return;

    try
    {
      await using var db = await dbFactory.CreateDbContextAsync(ct);
      var rawLower = rawForm.ToLowerInvariant();
      var existing = await db.SkillSynonyms
          .FirstOrDefaultAsync(s => s.RawForm.ToLower() == rawLower, ct);

      if (existing is null)
      {
        db.SkillSynonyms.Add(new SkillSynonym
        {
          Id            = Guid.NewGuid(),
          RawForm       = rawForm,
          CanonicalForm = canonicalForm,
          Source        = source,
          SeenCount     = 1,
          CreatedAt     = DateTime.UtcNow,
          UpdatedAt     = DateTime.UtcNow,
        });
        logger.LogInformation(
            "Auto-registered skill synonym: '{Raw}' → '{Canonical}' (source: {Source})",
            rawForm, canonicalForm, source);
      }
      else
      {
        existing.SeenCount++;
        existing.UpdatedAt = DateTime.UtcNow;
      }

      await db.SaveChangesAsync(ct);
      InvalidateCache();
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "Failed to record skill synonym: {Raw} → {Canonical}", rawForm, canonicalForm);
    }
  }

  public void InvalidateCache() => _cacheExpiry = DateTime.MinValue;

  public async Task<List<(string RawForm, string CanonicalForm)>> GetUncategorizedVariantsAsync(
      int limit = 100, CancellationToken ct = default)
  {
    await using var db = await dbFactory.CreateDbContextAsync(ct);
    var rows = await db.SkillSynonyms
        .AsNoTracking()
        .Where(s => s.Category == null && s.Source != "seeded")
        .OrderByDescending(s => s.SeenCount)
        .Take(limit)
        .Select(s => new { s.RawForm, s.CanonicalForm })
        .ToListAsync(ct);

    return rows.Select(r => (r.RawForm, r.CanonicalForm)).ToList();
  }

  public async Task PropagateCanonicalCategoryAsync(
      string canonicalForm, string category, CancellationToken ct = default)
  {
    if (string.IsNullOrWhiteSpace(canonicalForm) || string.IsNullOrWhiteSpace(category)) return;

    try
    {
      await using var db = await dbFactory.CreateDbContextAsync(ct);
      var variants = await db.SkillSynonyms
          .Where(s => s.CanonicalForm == canonicalForm && s.Category == null)
          .ToListAsync(ct);

      if (variants.Count == 0) return;

      foreach (var v in variants)
      {
        v.Category  = category;
        v.UpdatedAt = DateTime.UtcNow;
      }

      await db.SaveChangesAsync(ct);
      InvalidateCache();
      logger.LogDebug("Propagated category '{Category}' to {Count} variants of '{Canonical}'",
          category, variants.Count, canonicalForm);
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "Failed to propagate category for canonical '{Canonical}'", canonicalForm);
    }
  }
}
