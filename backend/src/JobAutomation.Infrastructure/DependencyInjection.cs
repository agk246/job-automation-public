using Hangfire;
using Hangfire.MemoryStorage;
using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Jobs;
using JobAutomation.Domain.Entities;
using JobAutomation.Infrastructure.Persistence;
using JobAutomation.Infrastructure.Persistence.Repositories;
using JobAutomation.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JobAutomation.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(
      this IServiceCollection services,
      IConfiguration config)
  {
    // ─────────────────────────────────────────────────────────────
    // Database
    // Phase 1 → SQLite
    // Phase 2 → PostgreSQL or Azure SQL (no code changes needed)
    // ─────────────────────────────────────────────────────────────
    var connectionString =
        config.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string not found.");

    services.AddDbContextFactory<AppDbContext>(options =>
        options.UseSqlite(connectionString));

    // Scoped DbContext via interface (clean architecture)
    services.AddScoped<IAppDbContext>(sp =>
        sp.GetRequiredService<IDbContextFactory<AppDbContext>>()
          .CreateDbContext());

    // ─────────────────────────────────────────────────────────────
    // ASP.NET Identity
    // Fixes SignInManager DI error
    // ─────────────────────────────────────────────────────────────
    services
        .AddIdentity<AppUser, IdentityRole>(options =>
        {
          // relaxed rules for demo
          options.Password.RequireDigit = false;
          options.Password.RequireUppercase = false;
          options.Password.RequireLowercase = false;
          options.Password.RequireNonAlphanumeric = false;
          options.Password.RequiredLength = 6;

          options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

    // ─────────────────────────────────────────────────────────────
    // Caching
    // Phase 1 → InMemory
    // Phase 2 → Redis
    // ─────────────────────────────────────────────────────────────
    services.AddMemoryCache();
    services.AddDistributedMemoryCache();

    // ─────────────────────────────────────────────────────────────
    // Hangfire background jobs
    // Phase 1 → InMemory
    // Phase 2 → PostgreSQL / SQL Server storage
    // ─────────────────────────────────────────────────────────────
    services.AddHangfire(config =>
        config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseMemoryStorage());

    services.AddHangfireServer();

    // ─────────────────────────────────────────────────────────────
    // Application services
    // ─────────────────────────────────────────────────────────────
    services.AddScoped<ITokenService, TokenService>();
    services.AddScoped<IRoleProfileService, RoleProfileService>();
    services.AddScoped<ISkillLearningRepository, SkillLearningRepository>();
    services.AddScoped<IEmbeddingCacheRepository, EmbeddingCacheRepository>();
    services.AddSingleton<ISkillSynonymRepository, SkillSynonymRepository>();
    services.AddSingleton<ISkillEquivalenceRepository, SkillEquivalenceRepository>();
    services.AddScoped<SkillSynonymConsolidationJob>();

    // automation services registered in AddAutomation()

    // ─────────────────────────────────────────────────────────────
    // HTTP Client with resilience (.NET 8 built-in Polly)
    // ─────────────────────────────────────────────────────────────
    services
        .AddHttpClient("resilient")
        .AddStandardResilienceHandler();

    return services;
  }
}
