namespace JobAutomation.Domain.Entities;

/// <summary>
/// Persists OpenAI embedding vectors so identical phrases are never sent to the API twice.
///
/// Library analogy: if an embedding is a "GPS coordinate in meaning space", this table
/// is the directory that remembers where each phrase was last located — so we don't
/// need to call OpenAI every time we want the coordinate for "microservices architecture".
///
/// TextHash: SHA-256 of the normalised text (lowercase+trimmed) — unique index key.
/// Vector:   raw float[] serialised as bytes (4 bytes × 1536 dims = 6 144 bytes per row).
/// Model:    embedding model name — index includes model so we can change models without
///           returning stale vectors from the old model.
/// </summary>
public class EmbeddingCache
{
  public long   Id        { get; set; }
  public string TextHash  { get; set; } = string.Empty;  // SHA-256 hex of normalised text
  public string Text      { get; set; } = string.Empty;  // original phrase (human-readable)
  public string Model     { get; set; } = string.Empty;  // e.g. "text-embedding-3-small"
  public byte[] Vector    { get; set; } = [];            // float[] as raw little-endian bytes
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
