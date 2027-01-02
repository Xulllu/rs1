using Market.Domain.Entities.Events;

namespace Market.Infrastructure.Database.Configurations.Events;

public sealed class EventCategoryConfiguration : IEntityTypeConfiguration<EventCategoryEntity>
{
    //Configuration for EventCategoryEntity Name, Slug(unique identifier for the tag to be used in the URL), IconName and Index for Slug with IsDeleted filter
    public void Configure(EntityTypeBuilder<EventCategoryEntity> builder)
    {
        builder.ToTable("EventCategories");

        builder.Property(x => x.PublicId)
            .HasDefaultValueSql("NEWID()")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(EventCategoryEntity.Constraints.NameMaxLength);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(EventCategoryEntity.Constraints.SlugMaxLength);

        builder.Property(x => x.IconName)
            .HasMaxLength(EventCategoryEntity.Constraints.IconNameMaxLength);

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}