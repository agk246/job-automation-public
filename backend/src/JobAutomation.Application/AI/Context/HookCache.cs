using Microsoft.Extensions.Caching.Memory;

namespace JobAutomation.Application.AI.Context;

public class HookCache
{
  private readonly IMemoryCache cache;
  private readonly ContextHookBuilder builder;

  public HookCache(
      IMemoryCache cache,
      ContextHookBuilder builder)
  {
    this.cache = cache;
    this.builder = builder;
  }

  public string GetHooks()
  {
    return cache.GetOrCreate(
        "resume_hooks_v2",           // v2 — forces immediate re-read of lighter payload
        entry =>
        {
          entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
          return builder.BuildJson();
        });
  }
}
