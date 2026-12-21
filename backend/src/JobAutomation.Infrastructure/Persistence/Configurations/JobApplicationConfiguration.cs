using JobAutomation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobAutomation.Infrastructure.Persistence.Configurations;

public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
  public void Configure(EntityTypeBuilder<JobApplication> builder)
  {
    builder.HasKey(a => a.Id);

    builder.HasOne(a => a.Job)
        .WithMany(j => j.Applications)
        .HasForeignKey(a => a.JobId)
        .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne(a => a.User)
        .WithMany(u => u.Applications)
        .HasForeignKey(a => a.UserId)
        .OnDelete(DeleteBehavior.Cascade);

    builder.HasIndex(a => new { a.UserId, a.Status });
  }
}
