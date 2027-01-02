using Market.Domain.Entities.Geography;

namespace Market.Infrastructure.Database.Configurations.Geography;

public sealed class VenueConfiguration : IEntityTypeConfiguration<VenueEntity>
{
    //Venues config has presicion(9,6) for GPS coordinates, because DatabaseConfiguration has presicion(18,6) for decimal type,
    //but GPS coordinates are in range of -90 to 90 for latitude and -180 to 180 for longitude,
    //so we need to use presicion(9,6) to avoid rounding errors.
    public void Configure(EntityTypeBuilder<VenueEntity> builder)
    {
        builder.ToTable("Venues");

        builder.Property(x => x.PublicId)
            .HasDefaultValueSql("NEWID()")
            .ValueGeneratedOnAdd();

        builder.HasIndex(x => x.PublicId).IsUnique();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(VenueEntity.Constraints.NameMaxLength);

        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(VenueEntity.Constraints.AddressMaxLength);

        builder.Property(x => x.Latitude).HasPrecision(9, 6);
        builder.Property(x => x.Longitude).HasPrecision(9, 6);

        builder.HasOne(x => x.City)
            .WithMany(c => c.Venues)
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}