using Market.Domain.Entities.Geography;

namespace Market.Infrastructure.Database.Configurations.Geography;

public sealed class CityConfiguration : IEntityTypeConfiguration<CityEntity>
{
    //Configuration for the CityEntity class in the database context. CityName and CountryCode config.
    public void Configure(EntityTypeBuilder<CityEntity> builder)
    {
        builder.ToTable("Cities");

        builder.Property(x => x.PublicId)
            .HasDefaultValueSql("NEWID()")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(CityEntity.Constraints.NameMaxLength);

        builder.Property(x => x.CountryCode)
            .IsRequired()
            .HasMaxLength(CityEntity.Constraints.CountryCodeLength)
            .IsFixedLength();

        builder.HasIndex(x => new { x.Name, x.CountryCode })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}