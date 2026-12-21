using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Resume.Pipeline;
using JobAutomation.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JobAutomation.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser>(options), IAppDbContext
{
  public DbSet<Job> Jobs => Set<Job>();
  public DbSet<JobApplication> JobApplications => Set<JobApplication>();
  public DbSet<UserSettings> UserSettings => Set<UserSettings>();
  public DbSet<ResumeVersion> ResumeVersions => Set<ResumeVersion>();
  public DbSet<RoleProfile> RoleProfiles => Set<RoleProfile>();
  public DbSet<DiscoveredSkill>  DiscoveredSkills  => Set<DiscoveredSkill>();
  public DbSet<SkillSynonym>     SkillSynonyms     => Set<SkillSynonym>();
  public DbSet<SkillEquivalence> SkillEquivalences => Set<SkillEquivalence>();
  public DbSet<EmbeddingCache>   EmbeddingCaches   => Set<EmbeddingCache>();

  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);
    builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

    builder.Entity<UserSettings>(e =>
    {
      e.HasKey(s => s.UserId);
      e.Property(s => s.UserId).HasMaxLength(128);
    });

    builder.Entity<DiscoveredSkill>(e =>
    {
      e.HasKey(d => d.Id);
      e.HasIndex(d => new { d.NormalizedSkill, d.JobDomain }).IsUnique();
      e.Property(d => d.Skill).HasMaxLength(200).IsRequired();
      e.Property(d => d.NormalizedSkill).HasMaxLength(200).IsRequired();
      e.Property(d => d.Category).HasMaxLength(50);
      e.Property(d => d.JobDomain).HasMaxLength(50).HasDefaultValue("General");
      e.Property(d => d.Source).HasMaxLength(30).HasDefaultValue("JobDescription");
    });

    builder.Entity<SkillSynonym>(e =>
    {
      e.HasKey(s => s.Id);
      e.HasIndex(s => s.RawForm).IsUnique();
      e.Property(s => s.RawForm).HasMaxLength(200).IsRequired();
      e.Property(s => s.CanonicalForm).HasMaxLength(200).IsRequired();
      e.Property(s => s.Source).HasMaxLength(30).HasDefaultValue("seeded");
      e.Property(s => s.Category).HasMaxLength(50);

      // Seed from SkillNormalizer.SeedMap — sorted for deterministic GUID assignment
      var seedDate = new DateTime(2026, 4, 18, 0, 0, 0, DateTimeKind.Utc);
      var seedRows = SkillNormalizer.SeedMap
          .OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
          .Select((kv, i) => new SkillSynonym
          {
            Id            = new Guid($"20260418-{i + 1:D4}-4000-a000-000000000000"),
            RawForm       = kv.Key,
            CanonicalForm = kv.Value,
            Source        = "seeded",
            SeenCount     = 1,
            CreatedAt     = seedDate,
            UpdatedAt     = seedDate,
          })
          .ToArray();
      e.HasData(seedRows);
    });

    builder.Entity<SkillEquivalence>(e =>
    {
      e.HasKey(eq => eq.Id);
      e.HasIndex(eq => new { eq.JobSkill, eq.ResumeEquivalent }).IsUnique();
      e.Property(eq => eq.JobSkill).HasMaxLength(200).IsRequired();
      e.Property(eq => eq.ResumeEquivalent).HasMaxLength(200).IsRequired();
      e.Property(eq => eq.Source).HasMaxLength(30).HasDefaultValue("seeded");

      // Seed from TransferabilityMap — flatten to (JobSkill, ResumeEquivalent) pairs
      var eqSeedDate = new DateTime(2026, 4, 19, 0, 0, 0, DateTimeKind.Utc);
      var eqSeedRows = TransferabilityMap.Equivalences
          .SelectMany(kv => kv.Value.Select(equiv => (JobSkill: kv.Key, Equiv: equiv)))
          .Distinct()
          .OrderBy(x => x.JobSkill, StringComparer.OrdinalIgnoreCase)
          .ThenBy(x => x.Equiv, StringComparer.OrdinalIgnoreCase)
          .Select((pair, i) => new SkillEquivalence
          {
            Id              = new Guid($"20260419-{i + 1:D4}-4000-a000-000000000000"),
            JobSkill        = pair.JobSkill,
            ResumeEquivalent = pair.Equiv,
            Source          = "seeded",
            CreatedAt       = eqSeedDate,
            UpdatedAt       = eqSeedDate,
          })
          .ToArray();
      e.HasData(eqSeedRows);
    });

    builder.Entity<EmbeddingCache>(e =>
    {
      e.HasKey(ec => ec.Id);
      // Unique on (TextHash, Model) — one cached vector per phrase per model version
      e.HasIndex(ec => new { ec.TextHash, ec.Model }).IsUnique();
      e.Property(ec => ec.TextHash).HasMaxLength(64).IsRequired();
      e.Property(ec => ec.Text).HasMaxLength(1000).IsRequired();
      e.Property(ec => ec.Model).HasMaxLength(60).IsRequired();
    });

    builder.Entity<RoleProfile>(e =>
    {
      e.HasKey(r => r.Id);
      e.HasIndex(r => r.RoleKey).IsUnique();
      e.Property(r => r.RoleKey).HasMaxLength(100).IsRequired();
      e.Property(r => r.DisplayName).HasMaxLength(200);
      e.Property(r => r.PrioritySkillsCsv).HasMaxLength(2000);
      e.Property(r => r.BoostWordsCsv).HasMaxLength(1000);

      // ── Seed data — the three default role profiles ─────────────────
      e.HasData(
        new RoleProfile
        {
          Id               = new Guid("11111111-0001-0001-0001-000000000001"),
          RoleKey          = "Backend.NET",
          DisplayName      = "Backend .NET Engineer",
          PrioritySkillsCsv = ".NET Core, C#, REST API, Microservices, SQL, Entity Framework, Performance Optimization",
          BoostWordsCsv    = "scalable, high-performance, distributed, clean architecture",
          IsActive         = true,
          DisplayOrder     = 1,
          CreatedAt        = new DateTime(2026, 4, 19, 0, 0, 0, DateTimeKind.Utc),
          UpdatedAt        = new DateTime(2026, 4, 19, 0, 0, 0, DateTimeKind.Utc),
        },
        new RoleProfile
        {
          Id               = new Guid("11111111-0002-0002-0002-000000000002"),
          RoleKey          = "FullStack.NET.Angular",
          DisplayName      = "Full Stack .NET + Angular",
          PrioritySkillsCsv = ".NET Core, Angular, TypeScript, RxJS, REST API, HTML, CSS",
          BoostWordsCsv    = "responsive UI, component-based, SPA, UX",
          IsActive         = true,
          DisplayOrder     = 2,
          CreatedAt        = new DateTime(2026, 4, 19, 0, 0, 0, DateTimeKind.Utc),
          UpdatedAt        = new DateTime(2026, 4, 19, 0, 0, 0, DateTimeKind.Utc),
        },
        new RoleProfile
        {
          Id               = new Guid("11111111-0003-0003-0003-000000000003"),
          RoleKey          = "Cloud.Azure",
          DisplayName      = "Cloud / Azure Engineer",
          PrioritySkillsCsv = "Azure, App Service, Azure Functions, Key Vault, Service Bus, CI/CD, Docker",
          BoostWordsCsv    = "cloud-native, resilient, scalable, secure",
          IsActive         = true,
          DisplayOrder     = 3,
          CreatedAt        = new DateTime(2026, 4, 19, 0, 0, 0, DateTimeKind.Utc),
          UpdatedAt        = new DateTime(2026, 4, 19, 0, 0, 0, DateTimeKind.Utc),
        }
      );
    });
  }

  public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
  {
    // Auto-update UpdatedAt on every save
    foreach (var entry in ChangeTracker.Entries<Domain.Common.BaseEntity>()
        .Where(e => e.State == EntityState.Modified))
    {
      entry.Entity.UpdatedAt = DateTime.UtcNow;
    }
    return base.SaveChangesAsync(cancellationToken);
  }
}
