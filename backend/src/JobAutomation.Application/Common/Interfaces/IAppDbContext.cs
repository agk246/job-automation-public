using JobAutomation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobAutomation.Application.Common.Interfaces;

public interface IAppDbContext
{
  DbSet<Job> Jobs { get; }
  DbSet<JobApplication> JobApplications { get; }
  DbSet<UserSettings> UserSettings { get; }
  DbSet<ResumeVersion> ResumeVersions { get; }
  DbSet<RoleProfile> RoleProfiles { get; }
  DbSet<DiscoveredSkill>  DiscoveredSkills  { get; }
  DbSet<SkillSynonym>     SkillSynonyms     { get; }
  DbSet<SkillEquivalence> SkillEquivalences { get; }

  Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
