using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Resume.Pipeline;
using JobAutomation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace JobAutomation.Infrastructure.Persistence.Repositories;

public class SkillLearningRepository(
    IDbContextFactory<AppDbContext> dbFactory,
    IMemoryCache cache)
    : ISkillLearningRepository
{
  private const string AllCategoriesCacheKey = "skillrepo:all_categories";
  private static readonly TimeSpan AllCategoriesTtl = TimeSpan.FromMinutes(10);

  // ── Re-categorize stale "Other" / null rows using improved guesser ────

  public async Task RecategorizeStaleSkillsAsync(CancellationToken ct = default)
  {
    await using var db = await dbFactory.CreateDbContextAsync(ct);

    // Fetch all rows that are "Other" or null — those the old guesser couldn't classify
    var stale = await db.DiscoveredSkills
        .Where(d => d.Category == null || d.Category == "Other")
        .ToListAsync(ct);

    if (stale.Count == 0) return;

    var improved = 0;
    foreach (var row in stale)
    {
      var newCategory = SkillCategoryGuesser.GuessName(row.Skill);
      if (newCategory != "Other" && newCategory != row.Category)
      {
        row.Category  = newCategory;
        row.UpdatedAt = DateTime.UtcNow;
        improved++;
      }
    }

    if (improved > 0)
    {
      await db.SaveChangesAsync(ct);
      cache.Remove(AllCategoriesCacheKey); // invalidate so next request picks up new categories
    }
  }

  // ── Record new skills ──────────────────────────────────────────────────

  public async Task<List<string>> RecordSkillsAsync(
      IEnumerable<string> skills,
      string source,
      string jobDomain,
      CancellationToken ct = default)
  {
    var skillList = skills
        .Where(s => !string.IsNullOrWhiteSpace(s) && s.Length is >= 2 and <= 200)
        .Select(s => s.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    if (skillList.Count == 0) return [];

    await using var db = await dbFactory.CreateDbContextAsync(ct);

    var normalizedList = skillList.Select(s => s.ToLowerInvariant()).ToList();

    // Load existing rows for this domain AND "General" so a domain change
    // between runs doesn't create a duplicate row with FrequencyCount reset to 1.
    var existing = await db.DiscoveredSkills
        .Where(d => normalizedList.Contains(d.NormalizedSkill)
                 && (d.JobDomain == jobDomain || d.JobDomain == "General"))
        .ToListAsync(ct);

    // Prefer the exact-domain row; fall back to the General row
    var existingMap = existing
        .GroupBy(d => d.NormalizedSkill, StringComparer.OrdinalIgnoreCase)
        .ToDictionary(
            g => g.Key,
            g => g.FirstOrDefault(r => r.JobDomain == jobDomain) ?? g.First(),
            StringComparer.OrdinalIgnoreCase);

    var toAdd = new List<DiscoveredSkill>();

    foreach (var skill in skillList)
    {
      var normalized = skill.ToLowerInvariant();

      if (existingMap.TryGetValue(normalized, out var record))
      {
        record.FrequencyCount++;
        record.LastSeenAt = DateTime.UtcNow;
        record.UpdatedAt  = DateTime.UtcNow;
      }
      else
      {
        toAdd.Add(new DiscoveredSkill
        {
          Skill           = skill,
          NormalizedSkill = normalized,
          Category        = SkillCategoryGuesser.GuessName(skill),
          JobDomain       = jobDomain,
          Source          = source,
          FrequencyCount  = 1,
          LastSeenAt      = DateTime.UtcNow,
          IsAiVerified    = false,
        });
      }
    }

    if (toAdd.Count > 0)
    {
      db.DiscoveredSkills.AddRange(toAdd);
      await db.SaveChangesAsync(ct);
      // New skills: invalidate both caches so the next request sees them immediately
      cache.Remove(AllCategoriesCacheKey);
      cache.Remove(DomainSkillsCacheKeyPrefix + jobDomain);
    }
    else
    {
      await db.SaveChangesAsync(ct);
    }

    return toAdd.Select(d => d.Skill).ToList();
  }

  // ── DB-cached categories (skip AI for known skills) ───────────────────

  public async Task<Dictionary<string, string>> GetCategoriesAsync(
      IEnumerable<string> skills,
      string jobDomain,
      CancellationToken ct = default)
  {
    var normalizedList = skills
        .Where(s => !string.IsNullOrWhiteSpace(s))
        .Select(s => s.ToLowerInvariant().Trim())
        .Distinct()
        .ToList();

    if (normalizedList.Count == 0) return [];

    await using var db = await dbFactory.CreateDbContextAsync(ct);

    // Only return skills with a non-null category (heuristic or AI-verified both count)
    var rows = await db.DiscoveredSkills
        .Where(d => normalizedList.Contains(d.NormalizedSkill)
                 && (d.JobDomain == jobDomain || d.JobDomain == "General")
                 && d.Category != null)
        .Select(d => new { d.Skill, d.Category, d.JobDomain })
        .ToListAsync(ct);

    // A skill can appear twice — once for the specific domain and once for "General".
    // Prefer the domain-specific row; fall back to the "General" one.
    return rows
        .GroupBy(r => r.Skill, StringComparer.OrdinalIgnoreCase)
        .ToDictionary(
            g => g.Key,
            g => (g.FirstOrDefault(r => r.JobDomain == jobDomain) ?? g.First()).Category!,
            StringComparer.OrdinalIgnoreCase);
  }

  // ── Global category lookup (10-min in-memory cache) ──────────────────

  public async Task<IReadOnlyDictionary<string, string>> GetAllCategoriesAsync(
      CancellationToken ct = default)
  {
    if (cache.TryGetValue(AllCategoriesCacheKey,
            out IReadOnlyDictionary<string, string>? cached) && cached is not null)
      return cached;

    await using var db = await dbFactory.CreateDbContextAsync(ct);

    var rows = await db.DiscoveredSkills
        .Where(d => d.Category != null)
        .Select(d => new { d.Skill, d.Category, d.JobDomain })
        .ToListAsync(ct);

    // Domain-specific row wins over General row (same priority as GetCategoriesAsync)
    var result = rows
        .GroupBy(r => r.Skill, StringComparer.OrdinalIgnoreCase)
        .ToDictionary(
            g => g.Key,
            g => (g.FirstOrDefault(r => r.JobDomain != "General") ?? g.First()).Category!,
            StringComparer.OrdinalIgnoreCase);

    var readOnly = (IReadOnlyDictionary<string, string>)result;
    cache.Set(AllCategoriesCacheKey, readOnly,
        new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = AllCategoriesTtl });

    return readOnly;
  }

  // ── Overwrite heuristic category with accurate AI result ──────────────

  public async Task UpdateCategoriesAsync(
      IEnumerable<(string Skill, string Category)> classifications,
      string jobDomain,
      CancellationToken ct = default)
  {
    var list = classifications.ToList();
    if (list.Count == 0) return;

    await using var db = await dbFactory.CreateDbContextAsync(ct);

    var normalizedList = list.Select(c => c.Skill.ToLowerInvariant()).ToList();

    var existing = await db.DiscoveredSkills
        .Where(d => normalizedList.Contains(d.NormalizedSkill) && d.JobDomain == jobDomain)
        .ToListAsync(ct);

    if (existing.Count == 0) return;

    var existingMap = existing.ToDictionary(d => d.NormalizedSkill, StringComparer.OrdinalIgnoreCase);

    foreach (var (skill, category) in list)
    {
      if (existingMap.TryGetValue(skill.ToLowerInvariant(), out var record))
      {
        record.Category     = category;
        record.IsAiVerified = true;
        record.UpdatedAt    = DateTime.UtcNow;
      }
    }

    await db.SaveChangesAsync(ct);
    cache.Remove(AllCategoriesCacheKey); // invalidate so next request reads updated categories
  }

  // ── Feedback recording ─────────────────────────────────────────────────

  public async Task RecordOptimizationFeedbackAsync(
      IEnumerable<string> gapSkills,
      IEnumerable<string> matchedSkills,
      string jobDomain,
      CancellationToken ct = default)
  {
    var gaps    = gapSkills.Select(s => s.ToLowerInvariant().Trim()).ToList();
    var matched = matchedSkills.Select(s => s.ToLowerInvariant().Trim()).ToList();
    var all     = gaps.Concat(matched).Distinct().ToList();

    if (all.Count == 0) return;

    await using var db = await dbFactory.CreateDbContextAsync(ct);

    var existing = await db.DiscoveredSkills
        .Where(d => all.Contains(d.NormalizedSkill) && d.JobDomain == jobDomain)
        .ToListAsync(ct);

    var existingMap = existing.ToDictionary(d => d.NormalizedSkill, StringComparer.OrdinalIgnoreCase);

    foreach (var skill in gaps)
      if (existingMap.TryGetValue(skill, out var r)) { r.GapCount++;   r.UpdatedAt = DateTime.UtcNow; }

    foreach (var skill in matched)
      if (existingMap.TryGetValue(skill, out var r)) { r.MatchCount++; r.UpdatedAt = DateTime.UtcNow; }

    await db.SaveChangesAsync(ct);
  }

  // ── Grouped query — the main read path ────────────────────────────────

  public async Task<List<SkillCategoryGroup>> GetGroupedByCategoryAsync(
      string? jobDomain = null,
      CancellationToken ct = default)
  {
    await using var db = await dbFactory.CreateDbContextAsync(ct);

    var query = db.DiscoveredSkills.AsQueryable();

    if (!string.IsNullOrWhiteSpace(jobDomain))
      query = query.Where(d => d.JobDomain == jobDomain || d.JobDomain == "General");

    var all = await query
        .OrderByDescending(d => d.FrequencyCount)
        .ToListAsync(ct);

    // Group in memory; null/empty category falls into "Other"
    return all
        .GroupBy(d => string.IsNullOrWhiteSpace(d.Category) ? "Other" : d.Category)
        .OrderBy(g => CategorySortOrder(g.Key))
        .Select(g => new SkillCategoryGroup(
            g.Key,
            g.Select(d => new SkillSummary(
                d.Skill,
                d.JobDomain,
                d.FrequencyCount,
                d.GapCount,
                d.MatchCount,
                d.LastSeenAt,
                d.IsAiVerified,
                d.CreatedAt,
                d.Source))
             .ToList()))
        .ToList();
  }

  // ── Standard queries ───────────────────────────────────────────────────

  public async Task<List<DiscoveredSkill>> GetFrequentSkillsAsync(
      string jobDomain,
      int minFrequency = 3,
      CancellationToken ct = default)
  {
    await using var db = await dbFactory.CreateDbContextAsync(ct);

    return await db.DiscoveredSkills
        .Where(d => (d.JobDomain == jobDomain || d.JobDomain == "General")
                 && d.FrequencyCount >= minFrequency)
        .OrderByDescending(d => d.FrequencyCount)
        .Take(50)
        .ToListAsync(ct);
  }

  public async Task<List<DiscoveredSkill>> GetPersistentGapSkillsAsync(
      string jobDomain,
      int minGapCount = 2,
      CancellationToken ct = default)
  {
    await using var db = await dbFactory.CreateDbContextAsync(ct);

    return await db.DiscoveredSkills
        .Where(d => (d.JobDomain == jobDomain || d.JobDomain == "General")
                 && d.GapCount >= minGapCount)
        .OrderByDescending(d => d.GapCount)
        .Take(30)
        .ToListAsync(ct);
  }

  public async Task<List<DiscoveredSkill>> GetTopMarketSkillsAsync(
      int topN = 20,
      CancellationToken ct = default)
  {
    await using var db = await dbFactory.CreateDbContextAsync(ct);

    return await db.DiscoveredSkills
        .OrderByDescending(d => d.FrequencyCount)
        .Take(topN)
        .ToListAsync(ct);
  }

  // ── Skill flag queries ────────────────────────────────────────────────

  public async Task<SkillFlagsConfig> GetSkillFlagsAsync(CancellationToken ct = default)
  {
    try
    {
      await using var db = await dbFactory.CreateDbContextAsync(ct);

      var flaggedRows = await db.DiscoveredSkills
          .Where(d => d.IsFoundation || d.IsComplementary)
          .Select(d => new { d.Skill, d.IsFoundation, d.IsComplementary })
          .ToListAsync(ct);

      var foundation    = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
      var complementary = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

      foreach (var row in flaggedRows)
      {
        if (row.IsFoundation)    foundation.Add(row.Skill);
        if (row.IsComplementary) complementary.Add(row.Skill);
      }

      return new SkillFlagsConfig(foundation, complementary);
    }
    catch
    {
      return SkillFlagsConfig.Empty;
    }
  }

  public async Task SetSkillFlagsAsync(
      string normalizedSkill,
      bool? isFoundation,
      bool? isComplementary,
      CancellationToken ct = default)
  {
    if (string.IsNullOrWhiteSpace(normalizedSkill)) return;

    await using var db = await dbFactory.CreateDbContextAsync(ct);
    var row = await db.DiscoveredSkills
        .FirstOrDefaultAsync(d => d.NormalizedSkill == normalizedSkill.ToLowerInvariant(), ct);

    if (row is null) return;

    if (isFoundation.HasValue)    row.IsFoundation    = isFoundation.Value;
    if (isComplementary.HasValue) row.IsComplementary = isComplementary.Value;
    row.UpdatedAt = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);
  }

  // ── Domain skill set (10-min cache) ───────────────────────────────────

  private const string DomainSkillsCacheKeyPrefix = "skillrepo:domain_skills:";

  public async Task<HashSet<string>> GetKnownDomainSkillsAsync(
      string jobDomain,
      CancellationToken ct = default)
  {
    var key = DomainSkillsCacheKeyPrefix + jobDomain;

    if (cache.TryGetValue(key, out HashSet<string>? cached) && cached is not null)
      return cached;

    await using var db = await dbFactory.CreateDbContextAsync(ct);

    var skills = await db.DiscoveredSkills
        .Where(d => d.JobDomain == jobDomain || d.JobDomain == "General")
        .Select(d => d.Skill)
        .ToListAsync(ct);

    var result = new HashSet<string>(skills, StringComparer.OrdinalIgnoreCase);
    cache.Set(key, result,
        new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = AllCategoriesTtl });

    return result;
  }

  // ── Helpers ────────────────────────────────────────────────────────────

  private static int CategorySortOrder(string category) => category switch
  {
    "Language"        => 1,
    "Framework"       => 2,
    "Database"        => 3,
    "Cloud"           => 4,
    "DevOps"          => 5,
    "DataEngineering" => 6,
    "AI"              => 7,
    "Security"        => 8,
    "Architecture"    => 9,
    "Messaging"       => 10,
    "Testing"         => 11,
    "Tool"            => 12,
    _                 => 99,
  };
}
