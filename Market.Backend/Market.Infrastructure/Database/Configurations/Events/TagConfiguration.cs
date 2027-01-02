using Market.Domain.Entities.Events;

namespace Market.Infrastructure.Database.Configurations.Events;

public sealed class TagConfiguration : IEntityTypeConfiguration<TagEntity>
{
    //Configuration for TagEntity Name, Slug(unique identifier for the tag to be used in the URL) and Index for Slug with IsDeleted filter
    public void Configure(EntityTypeBuilder<TagEntity> builder)
    {
        builder.ToTable("Tags");

        builder.Property(x => x.PublicId)
            .HasDefaultValueSql("NEWID()")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(TagEntity.Constraints.NameMaxLength);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(TagEntity.Constraints.SlugMaxLength);

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}