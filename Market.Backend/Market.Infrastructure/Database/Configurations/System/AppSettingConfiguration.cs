using Market.Domain.Entities.System;

namespace Market.Infrastructure.Database.Configurations.System
{
    public sealed class AppSettingConfiguration : IEntityTypeConfiguration<AppSettingEntity>
    {
        public void Configure(EntityTypeBuilder<AppSettingEntity> builder)
        {
            builder.ToTable("AppSettings");

            builder.Property(x => x.PlatformFeePercent).HasPrecision(5, 2);
        }
    }
}