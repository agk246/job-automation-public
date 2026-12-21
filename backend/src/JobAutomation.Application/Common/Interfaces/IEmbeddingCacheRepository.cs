namespace JobAutomation.Application.Common.Interfaces;

/// <summary>
/// Persists and retrieves embedding vectors so the same phrase is never sent to
/// the OpenAI embedding API more than once.
///
/// Library analogy: if an embedding is a GPS coordinate in "meaning space",
/// this repository is the directory that remembers where each phrase lives —
/// look it up before asking OpenAI.
/// </summary>
public interface IEmbeddingCacheRepository
{
  /// <summary>
  /// Returns the cached embedding vector for the given text + model pair, or null if not cached.
  /// Text is normalised (lowercase, trimmed) before lookup.
  /// </summary>
  Task<float[]?> GetAsync(string text, string model, CancellationToken ct = default);

  /// <summary>
  /// Persists a new embedding vector. No-op if an entry for this text+model already exists.
  /// </summary>
  Task SaveAsync(string text, string model, float[] vector, CancellationToken ct = default);
}
