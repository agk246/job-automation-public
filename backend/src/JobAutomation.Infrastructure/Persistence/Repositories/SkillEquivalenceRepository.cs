using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace JobAutomation.Infrastructure.Persistence.Repositories;

/// <summary>
/// DB-backed transferability map with a 10-minute in-memory cache.
/// Registered as Singleton — uses IDbContextFactory to create short-lived DbContexts.
/// </summary>
public class SkillEquivalenceRepository(
    IDbContextFactory<AppDbContext> dbFactory,
    ILogger<SkillEquivalenceRepository> logger) : ISkillEquivalenceRepository
{
  private Dictionary<string, string[]>? _cache;
  private DateTime                       _cacheExpiry = DateTime.MinValue;
  private readonly SemaphoreSlim         _lock = new(1, 1);
  private static readonly TimeSpan       CacheTtl = TimeSpan.FromMinutes(10);

  public async Task<Dictionary<string, string[]>> GetMapAsync(CancellationToken ct = default)
  {
    if (_cache is not null && DateTime.UtcNow < _cacheExpiry)
      return _cache;

    await _lock.WaitAsync(ct);
    try
    {
      if (_cache is not null && DateTime.UtcNow < _cacheExpiry)
        return _cache;

      await using var db = await dbFactory.CreateDbContextAsync(ct);
      var rows = await db.SkillEquivalences
          .AsNoTracking()
          .Select(e => new { e.JobSkill, e.ResumeEquivalent })
          .ToListAsync(ct);

      _cache = rows
          .GroupBy(r => r.JobSkill, StringComparer.OrdinalIgnoreCase)
          .ToDictionary(
              g => g.Key,
              g => g.Select(r => r.ResumeEquivalent).ToArray(),
              StringComparer.OrdinalIgnoreCase);

      _cacheExpiry = DateTime.UtcNow.Add(CacheTtl);
      logger.LogDebug("SkillEquivalence cache loaded: {Count} job skills", _cache.Count);
      return _cache;
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "SkillEquivalence cache load failed — returning empty map (static TransferabilityMap will be used as fallback)");
      _cache = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
      _cacheExpiry = DateTime.UtcNow.AddMinutes(1); // retry after 1 min
      return _cache;
    }
    finally { _lock.Release(); }
  }

  public async Task AddEquivalentAsync(
      string jobSkill,
      string resumeEquivalent,
      string source = "auto",
      CancellationToken ct = default)
  {
    if (string.IsNullOrWhiteSpace(jobSkill) || string.IsNullOrWhiteSpace(resumeEquivalent)) return;
    if (jobSkill.Equals(resumeEquivalent, StringComparison.OrdinalIgnoreCase)) return;

    try
    {
      await using var db = await dbFactory.CreateDbContextAsync(ct);
      var exists = await db.SkillEquivalences
          .AnyAsync(e => e.JobSkill == jobSkill && e.ResumeEquivalent == resumeEquivalent, ct);

      if (!exists)
      {
        db.SkillEquivalences.Add(new SkillEquivalence
        {
          Id              = Guid.NewGuid(),
          JobSkill        = jobSkill,
          ResumeEquivalent = resumeEquivalent,
          Source          = source,
          CreatedAt       = DateTime.UtcNow,
          UpdatedAt       = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(ct);
        InvalidateCache();
        logger.LogInformation(
            "Added skill equivalence: '{JobSkill}' ↔ '{Equiv}' (source: {Source})",
            jobSkill, resumeEquivalent, source);
      }
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "Failed to add equivalence: {JobSkill} → {Equiv}", jobSkill, resumeEquivalent);
    }
  }

  public void InvalidateCache() => _cacheExpiry = DateTime.MinValue;
}
