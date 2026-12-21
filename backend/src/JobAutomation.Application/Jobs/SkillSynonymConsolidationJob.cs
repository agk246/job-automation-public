using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Resume.Pipeline;
using Microsoft.Extensions.Logging;

namespace JobAutomation.Application.Jobs;

/// <summary>
/// Hangfire recurring job — runs every 6 hours.
///
/// Learning loop:
///   1. Load auto-detected synonym variants that have no category yet.
///   2. For each canonical form, check DiscoveredSkills for an existing AI-verified category.
///   3. For canonicals still uncategorized, call ClassifySkillsAsync in batches of 20.
///   4. Persist new AI classifications back to DiscoveredSkills.
///   5. Propagate the resolved category to ALL synonym rows sharing that canonical form.
///
/// Result: every skill variant (e.g. "node js", "nodejs", "node.js") ends up with
/// the same category as its canonical ("Node.js" → Framework), enabling the optimizer
/// to group skills correctly without re-classifying on every resume run.
/// </summary>
public class SkillSynonymConsolidationJob(
    ISkillSynonymRepository synonymRepo,
    ISkillLearningRepository skillRepo,
    IAIService ai,
    ILogger<SkillSynonymConsolidationJob> logger)
{
  private const int BatchSize   = 20;   // max skills per AI classify call
  private const int VariantPage = 100;  // variants fetched per job run

  public async Task RunAsync(CancellationToken ct = default)
  {
    logger.LogInformation("SkillSynonymConsolidationJob starting");

    // ── Step 1: uncategorized auto-detected variants ──────────────────
    var variants = await synonymRepo.GetUncategorizedVariantsAsync(VariantPage, ct);
    if (variants.Count == 0)
    {
      logger.LogInformation("SkillSynonymConsolidationJob: nothing to categorize");
      return;
    }

    // ── Step 2: group by canonical; deduplicate ───────────────────────
    var canonicals = variants
        .Select(v => v.CanonicalForm)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    // ── Step 3: look up existing AI-verified categories (no AI call needed) ─
    var cachedCats = await skillRepo.GetCategoriesAsync(canonicals, "General", ct);

    var resolved    = new List<(string Canonical, string Category)>();
    var needsAI     = new List<string>();

    foreach (var canonical in canonicals)
    {
      if (cachedCats.TryGetValue(canonical, out var cat))
        resolved.Add((canonical, cat));
      else
        needsAI.Add(canonical);
    }

    // ── Step 4: AI-classify remaining in batches ─────────────────────
    if (needsAI.Count > 0)
    {
      foreach (var batch in needsAI.Chunk(BatchSize))
      {
        try
        {
          var classified = await ai.ClassifySkillsAsync(batch.ToList(), ct);

          // Persist to DiscoveredSkills so future runs skip AI
          await skillRepo.RecordSkillsAsync(batch, "SynonymConsolidation", "General", ct);
          await skillRepo.UpdateCategoriesAsync(
              classified.Select(c => (c.Skill, c.Category.ToString())), "General", ct);

          foreach (var cs in classified)
            resolved.Add((cs.Skill, cs.Category.ToString()));
        }
        catch (Exception ex)
        {
          logger.LogWarning(ex, "AI classification failed for batch; will retry next run");
        }
      }
    }

    // ── Step 5: propagate category → all synonym variants ────────────
    var propagated = 0;
    foreach (var (canonical, category) in resolved)
    {
      await synonymRepo.PropagateCanonicalCategoryAsync(canonical, category, ct);
      propagated++;
    }

    logger.LogInformation(
        "SkillSynonymConsolidationJob complete — {Total} variants processed, " +
        "{CachedHits} from cache, {AiCalls} AI-classified, {Propagated} canonical groups updated",
        variants.Count, resolved.Count - needsAI.Count, needsAI.Count, propagated);
  }
}
