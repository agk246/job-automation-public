using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Resume.Pipeline;
using JobAutomation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace JobAutomation.Infrastructure.Services;

/// <summary>
/// Reads and writes RoleProfile rows with a 10-minute memory cache.
/// Cache is invalidated on every write so reads are always fresh after changes.
/// </summary>
public sealed class RoleProfileService(IAppDbContext db, IMemoryCache cache)
    : IRoleProfileService
{
  private const string CacheKey    = "role_profiles_all";
  private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);

  // ── Read ──────────────────────────────────────────────────────────────

  public async Task<IReadOnlyList<RoleProfileDto>> GetAllActiveAsync(CancellationToken ct = default)
  {
    if (cache.TryGetValue(CacheKey, out IReadOnlyList<RoleProfileDto>? cached) && cached is not null)
      return cached;

    var rows = await db.RoleProfiles
        .AsNoTracking()
        .Where(r => r.IsActive)
        .OrderBy(r => r.DisplayOrder)
        .ToListAsync(ct);

    var dtos = rows.Select(ToDto).ToList().AsReadOnly();
    cache.Set(CacheKey, (IReadOnlyList<RoleProfileDto>)dtos, CacheTtl);
    return dtos;
  }

  public async Task<RoleProfileDto?> GetByKeyAsync(string roleKey, CancellationToken ct = default)
  {
    var all = await GetAllActiveAsync(ct);
    return all.FirstOrDefault(p => p.RoleKey.Equals(roleKey, StringComparison.OrdinalIgnoreCase))
        ?? await FetchUncachedByKeyAsync(roleKey, ct);
  }

  // ── Write ─────────────────────────────────────────────────────────────

  public async Task<RoleProfileDto> UpsertAsync(RoleProfileDto dto, CancellationToken ct = default)
  {
    var existing = await db.RoleProfiles
        .FirstOrDefaultAsync(r => r.RoleKey == dto.RoleKey, ct);

    if (existing is null)
    {
      existing = new RoleProfile { RoleKey = dto.RoleKey };
      db.RoleProfiles.Add(existing);
    }

    existing.DisplayName     = dto.DisplayName;
    existing.PrioritySkillsCsv = ToCsv(dto.PrioritySkills);
    existing.BoostWordsCsv   = ToCsv(dto.BoostWords);
    existing.IsActive        = dto.IsActive;
    existing.DisplayOrder    = dto.DisplayOrder;

    await db.SaveChangesAsync(ct);
    cache.Remove(CacheKey);

    return ToDto(existing);
  }

  public async Task DeleteAsync(string roleKey, CancellationToken ct = default)
  {
    var row = await db.RoleProfiles
        .FirstOrDefaultAsync(r => r.RoleKey == roleKey, ct);

    if (row is not null)
    {
      row.IsActive = false;
      await db.SaveChangesAsync(ct);
      cache.Remove(CacheKey);
    }
  }

  // ── Helpers ───────────────────────────────────────────────────────────

  private static RoleProfileDto ToDto(RoleProfile r) =>
      new(r.RoleKey,
          r.DisplayName,
          FromCsv(r.PrioritySkillsCsv),
          FromCsv(r.BoostWordsCsv),
          r.IsActive,
          r.DisplayOrder);

  private static List<string> FromCsv(string csv) =>
      string.IsNullOrWhiteSpace(csv)
          ? []
          : [..csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];

  private static string ToCsv(IEnumerable<string> items) =>
      string.Join(", ", items.Where(s => !string.IsNullOrWhiteSpace(s)));

  private async Task<RoleProfileDto?> FetchUncachedByKeyAsync(string roleKey, CancellationToken ct)
  {
    var row = await db.RoleProfiles
        .AsNoTracking()
        .FirstOrDefaultAsync(r => r.RoleKey == roleKey && r.IsActive, ct);

    return row is null ? null : ToDto(row);
  }
}
