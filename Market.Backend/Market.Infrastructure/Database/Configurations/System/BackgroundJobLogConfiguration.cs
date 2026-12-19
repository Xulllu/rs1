using Market.Domain.Entities.System;

namespace Market.Infrastructure.Database.Configurations.System;

public sealed class BackgroundJobLogConfiguration : IEntityTypeConfiguration<BackgroundJobLogEntity>
{
    //config for background job log entity
    public void Configure(EntityTypeBuilder<BackgroundJobLogEntity> builder)
    {
        builder.ToTable("BackgroundJobLogs");

        builder.Property(x => x.JobName)
            .IsRequired()
            .HasMaxLength(BackgroundJobLogEntity.Constraints.JobNameMaxLength);

        builder.Property(x => x.Details)
            .HasMaxLength(BackgroundJobLogEntity.Constraints.DetailsMaxLength);
    }
}