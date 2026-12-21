using System.Text.RegularExpressions;
using JobAutomation.Application.Common.Interfaces;

namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Semantic upgrade pass — runs after the deterministic ResumeSkillMapper waterfall.
/// For each GAP skill, computes cosine similarity against resume segments using
/// OpenAI text-embedding-3-small vectors. Upgrades GAP → PARTIAL or DIRECT when
/// the resume expresses the same concept using different words.
///
/// ELI5 analogy: keyword matching is like searching for an exact book title.
/// Semantic matching is like a librarian who read every book and shelves them by
/// meaning — "distributed computing" sits right next to "microservices" even
/// though neither title appears in the other book.
/// </summary>
public static class SemanticSkillMatcher
{
  private const float DirectThreshold  = 0.85f;
  private const float PartialThreshold = 0.72f;
  private const int MaxSegments = 150;

  public record SemanticMatchResult(
      string Skill,
      string UpgradedCoverage,  // "DIRECT" | "PARTIAL"
      float  Score,
      string MatchedSegment);

  /// <summary>
  /// For each skill in <paramref name="gapSkills"/>, finds the closest-matching
  /// segment in the resume by cosine similarity of their embedding vectors.
  /// Returns only those skills whose best score exceeds a threshold.
  /// </summary>
  public static async Task<List<SemanticMatchResult>> MatchAsync(
      List<string> gapSkills,
      string resumeText,
      IAIService ai,
      IEmbeddingCacheRepository cache,
      string embeddingModel,
      CancellationToken ct = default)
  {
    if (gapSkills.Count == 0 || string.IsNullOrWhiteSpace(resumeText))
      return [];

    var segments = SplitIntoSegments(resumeText);
    if (segments.Count == 0) return [];

    // ── Step 1: Check DB cache for all required embeddings ───────────────
    var allTexts = gapSkills.Concat(segments)
        .Select(t => t.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var embeddings = new Dictionary<string, float[]>(StringComparer.OrdinalIgnoreCase);
    var uncached   = new List<string>();

    foreach (var text in allTexts)
    {
      var hit = await cache.GetAsync(text, embeddingModel, ct);
      if (hit is not null) embeddings[text] = hit;
      else                 uncached.Add(text);
    }

    // ── Step 2: Batch-fetch uncached embeddings (single API round-trip) ──
    if (uncached.Count > 0)
    {
      var batch = await ai.GenerateEmbeddingsBatchAsync(uncached, ct);
      foreach (var (text, vec) in batch)
      {
        embeddings[text] = vec;
        _ = cache.SaveAsync(text, embeddingModel, vec, CancellationToken.None);
      }
    }

    // ── Step 3: Compute cosine similarities and collect upgrades ─────────
    var results = new List<SemanticMatchResult>();

    foreach (var skill in gapSkills)
    {
      if (!embeddings.TryGetValue(skill, out var skillVec)) continue;

      var bestScore   = 0f;
      var bestSegment = string.Empty;

      foreach (var seg in segments)
      {
        if (!embeddings.TryGetValue(seg, out var segVec)) continue;
        var score = CosineSimilarity(skillVec, segVec);
        if (score > bestScore) { bestScore = score; bestSegment = seg; }
      }

      if (bestScore >= DirectThreshold)
        results.Add(new SemanticMatchResult(skill, "DIRECT",  bestScore, bestSegment));
      else if (bestScore >= PartialThreshold)
        results.Add(new SemanticMatchResult(skill, "PARTIAL", bestScore, bestSegment));
    }

    return results;
  }

  // ── Splits resume into meaningful, non-trivial lines ──────────────────
  private static List<string> SplitIntoSegments(string resumeText) =>
      resumeText
          .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
          .Select(l => Regex.Replace(l, @"^[•\-–*■|]\s*", "").Trim())
          .Where(l => l.Length >= 20 && !IsHeading(l))
          .Distinct(StringComparer.OrdinalIgnoreCase)
          .Take(MaxSegments)
          .ToList();

  // Short ALL-CAPS lines are section headings; label-only lines (e.g. "Role :") are skipped
  private static bool IsHeading(string line) =>
      (line.Length < 35 && line == line.ToUpperInvariant()) ||
      Regex.IsMatch(line, @"^\w[\w\s]{0,30}:\s*$");

  private static float CosineSimilarity(float[] a, float[] b)
  {
    if (a.Length != b.Length) return 0f;
    float dot = 0f, magA = 0f, magB = 0f;
    for (int i = 0; i < a.Length; i++)
    {
      dot  += a[i] * b[i];
      magA += a[i] * a[i];
      magB += b[i] * b[i];
    }
    return (magA == 0f || magB == 0f) ? 0f : dot / (MathF.Sqrt(magA) * MathF.Sqrt(magB));
  }
}
