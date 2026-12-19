using Market.Domain.Entities.Events;

namespace Market.Infrastructure.Database.Configurations.Events;

public sealed class EventConfiguration : IEntityTypeConfiguration<EventEntity>
{
    //Configuration for EventEntity Title, Slug(unique identifier for the tag to be used in the URL),
    //Description, BannerImageUrl, OnlineMeetingUrl, OrganizerId, CategoryId and VenueId with IsDeleted filter
    public void Configure(EntityTypeBuilder<EventEntity> builder)
    {
        builder.ToTable("Events");

        builder.HasIndex(x => x.PublicId).IsUnique();

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(EventEntity.Constraints.TitleMaxLength);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(EventEntity.Constraints.SlugMaxLength);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(EventEntity.Constraints.DescriptionMaxLength);

        builder.Property(x => x.BannerImageUrl)
            .HasMaxLength(EventEntity.Constraints.BannerImageUrlMaxLength);

        builder.Property(x => x.OnlineMeetingUrl)
            .HasMaxLength(EventEntity.Constraints.OnlineMeetingUrlMaxLength);

        builder.HasOne(x => x.Organizer)
            .WithMany(u => u.OrganizedEvents)
            .HasForeignKey(x => x.OrganizerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Venue)
            .WithMany()
            .HasForeignKey(x => x.VenueId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}