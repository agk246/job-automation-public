using JobAutomation.Domain.Entities;

namespace JobAutomation.Application.Common.Interfaces;

/// <summary>
/// Persists and queries the skill intelligence layer.
///
/// Every optimization feeds this repository so future optimizations benefit
/// from accumulated market knowledge — which skills appear frequently,
/// which are consistently gaps, and which map to the candidate's domain.
///
/// Category lifecycle:
///   1. RecordSkillsAsync  → instant heuristic via SkillCategoryGuesser
///   2. UpdateCategoriesAsync → AI-classified result overwrites the heuristic
///   3. GetGroupedByCategoryAsync → returns skills bucketed by category
/// </summary>
public interface ISkillLearningRepository
{
  /// <summary>
  /// Re-applies SkillCategoryGuesser to every row currently stored as "Other" or null.
  /// Called once on app startup to fix stale heuristic-classified rows.
  /// The 6-hour Hangfire job will follow up with AI classification for anything
  /// the guesser still cannot resolve.
  /// </summary>
  Task RecategorizeStaleSkillsAsync(CancellationToken ct = default);

  /// <summary>
  /// Upsert all skills observed in a job description or resume.
  /// Assigns a heuristic category immediately (no AI call).
  /// Returns the list of skill names that were newly inserted (not previously seen).
  /// </summary>
  Task<List<string>> RecordSkillsAsync(
      IEnumerable<string> skills,
      string source,
      string jobDomain,
      CancellationToken ct = default);

  /// <summary>
  /// Returns a skill→category map for skills that already have an AI-verified category in the DB.
  /// Used to avoid re-classifying skills that were already classified in a prior run.
  /// Only returns skills with a non-null, non-heuristic category (i.e. set by UpdateCategoriesAsync).
  /// </summary>
  Task<Dictionary<string, string>> GetCategoriesAsync(
      IEnumerable<string> skills,
      string jobDomain,
      CancellationToken ct = default);

  /// <summary>
  /// Returns ALL skills with an AI-verified category from the DB (regardless of domain).
  /// Used as a global lookup at the start of each optimization so the SKILLS section
  /// normalizer can place every known technology in the right group without any AI call.
  /// Result is cached in memory (10 min TTL) — safe to call at the top of every request.
  /// </summary>
  Task<IReadOnlyDictionary<string, string>> GetAllCategoriesAsync(
      CancellationToken ct = default);

  /// <summary>
  /// Overwrites the heuristic category with the accurate AI-classified result.
  /// Called after ClassifySkillsAsync completes.
  /// Only updates rows that already exist — never inserts.
  /// </summary>
  Task UpdateCategoriesAsync(
      IEnumerable<(string Skill, string Category)> classifications,
      string jobDomain,
      CancellationToken ct = default);

  /// <summary>
  /// Records gap and match outcomes from one optimization run.
  /// GapCount++ for unmatched skills; MatchCount++ for direct/partial skills.
  /// </summary>
  Task RecordOptimizationFeedbackAsync(
      IEnumerable<string> gapSkills,
      IEnumerable<string> matchedSkills,
      string jobDomain,
      CancellationToken ct = default);

  /// <summary>
  /// Returns all discovered skills grouped by category.
  /// Optionally filtered by domain (null = all domains).
  /// Each group is ordered by FrequencyCount descending.
  /// </summary>
  Task<List<SkillCategoryGroup>> GetGroupedByCategoryAsync(
      string? jobDomain = null,
      CancellationToken ct = default);

  /// <summary>
  /// Returns skills seen ≥ minFrequency times in the given job domain.
  /// Used to augment the skill-matching context before optimization.
  /// </summary>
  Task<List<DiscoveredSkill>> GetFrequentSkillsAsync(
      string jobDomain,
      int minFrequency = 3,
      CancellationToken ct = default);

  /// <summary>
  /// Returns skills that were gaps ≥ minGapCount times — persistent weaknesses.
  /// Used to inject targeted prompting in the training loop.
  /// </summary>
  Task<List<DiscoveredSkill>> GetPersistentGapSkillsAsync(
      string jobDomain,
      int minGapCount = 2,
      CancellationToken ct = default);

  /// <summary>
  /// Returns the top N most frequent skills across all domains.
  /// Used for market-trend insight on the frontend.
  /// </summary>
  Task<List<DiscoveredSkill>> GetTopMarketSkillsAsync(
      int topN = 20,
      CancellationToken ct = default);

  /// <summary>
  /// Returns all skill names that have ever been recorded for the given job domain
  /// (from both JD and resume sources). Used as a self-learning domain relevance
  /// filter: if a resume skill has been seen in this domain before, it is kept
  /// during SKILLS section filtering instead of being checked against the hardcoded
  /// TechEcosystemMap. Grows automatically with every optimization run.
  /// Result is cached in memory (10 min TTL).
  /// </summary>
  Task<HashSet<string>> GetKnownDomainSkillsAsync(
      string jobDomain,
      CancellationToken ct = default);

  /// <summary>
  /// Returns two sets of skill names flagged in the DB:
  /// Foundation skills (always kept in SKILLS section) and
  /// Complementary skills (kept even when not in the JD).
  /// </summary>
  Task<SkillFlagsConfig> GetSkillFlagsAsync(CancellationToken ct = default);

  /// <summary>
  /// Sets IsFoundation and/or IsComplementary on an existing DiscoveredSkill row.
  /// No-op if the skill is not yet in the DB.
  /// </summary>
  Task SetSkillFlagsAsync(
      string normalizedSkill,
      bool? isFoundation,
      bool? isComplementary,
      CancellationToken ct = default);
}

/// <summary>
/// DB-sourced skill flag sets used by ResumeFormatter to decide which skills
/// survive the SKILLS section filter.  Merges with hardcoded baseline sets at runtime.
/// </summary>
public record SkillFlagsConfig(
    HashSet<string> FoundationSkills,
    HashSet<string> ComplementarySkills)
{
  public static readonly SkillFlagsConfig Empty =
      new(new HashSet<string>(StringComparer.OrdinalIgnoreCase),
          new HashSet<string>(StringComparer.OrdinalIgnoreCase));
}

/// <summary>One category bucket returned by GetGroupedByCategoryAsync.</summary>
public record SkillCategoryGroup(
    string Category,
    List<SkillSummary> Skills);

/// <summary>Lightweight projection — avoids sending full DiscoveredSkill to the API layer.</summary>
public record SkillSummary(
    string   Skill,
    string   JobDomain,
    int      FrequencyCount,
    int      GapCount,
    int      MatchCount,
    DateTime LastSeenAt,
    bool     IsAiVerified,
    DateTime CreatedAt,   // first time this skill was ever inserted — identifies truly new skills
    string   Source);     // JobDescription | Resume
