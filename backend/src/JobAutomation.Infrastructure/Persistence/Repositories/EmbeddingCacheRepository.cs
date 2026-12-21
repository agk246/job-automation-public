using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace JobAutomation.Infrastructure.Persistence.Repositories;

public class EmbeddingCacheRepository(IDbContextFactory<AppDbContext> dbFactory)
    : IEmbeddingCacheRepository
{
  public async Task<float[]?> GetAsync(string text, string model, CancellationToken ct = default)
  {
    var hash = Hash(text);
    await using var db = await dbFactory.CreateDbContextAsync(ct);

    var row = await db.EmbeddingCaches
        .AsNoTracking()
        .FirstOrDefaultAsync(e => e.TextHash == hash && e.Model == model, ct);

    return row is null ? null : BytesToFloats(row.Vector);
  }

  public async Task SaveAsync(string text, string model, float[] vector, CancellationToken ct = default)
  {
    var hash = Hash(text);
    await using var db = await dbFactory.CreateDbContextAsync(ct);

    // Skip if already cached (race condition safe — unique index prevents duplicates)
    var exists = await db.EmbeddingCaches
        .AnyAsync(e => e.TextHash == hash && e.Model == model, ct);

    if (exists) return;

    db.EmbeddingCaches.Add(new EmbeddingCache
    {
      TextHash  = hash,
      Text      = text.Trim().ToLowerInvariant()[..Math.Min(text.Length, 1000)],
      Model     = model,
      Vector    = FloatsToBytes(vector),
      CreatedAt = DateTime.UtcNow,
    });

    try { await db.SaveChangesAsync(ct); }
    catch (DbUpdateException) { /* unique constraint race — another request saved first, ignore */ }
  }

  // SHA-256 of normalised text → 64-char hex string used as the cache key
  private static string Hash(string text) =>
      Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text.Trim().ToLowerInvariant())));

  // float[] ↔ byte[] conversion using raw memory layout (4 bytes per float, little-endian)
  private static byte[] FloatsToBytes(float[] floats)
  {
    var bytes = new byte[floats.Length * sizeof(float)];
    MemoryMarshal.AsBytes(floats.AsSpan()).CopyTo(bytes);
    return bytes;
  }

  private static float[] BytesToFloats(byte[] bytes)
  {
    var floats = new float[bytes.Length / sizeof(float)];
    MemoryMarshal.Cast<byte, float>(bytes).CopyTo(floats);
    return floats;
  }
}
