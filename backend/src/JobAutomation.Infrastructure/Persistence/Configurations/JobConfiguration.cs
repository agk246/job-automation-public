using JobAutomation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobAutomation.Infrastructure.Persistence.Configurations;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
  public void Configure(EntityTypeBuilder<Job> builder)
  {
    builder.HasKey(j => j.Id);
    builder.Property(j => j.Title).IsRequired().HasMaxLength(300);
    builder.Property(j => j.Company).IsRequired().HasMaxLength(200);
    builder.Property(j => j.Location).HasMaxLength(200);
    builder.Property(j => j.Url).HasMaxLength(1000);
    builder.Property(j => j.Source).HasMaxLength(100);
    builder.Property(j => j.Salary).HasMaxLength(100);

    builder.HasIndex(j => j.Source);
    builder.HasIndex(j => j.CreatedAt);
  }
}
