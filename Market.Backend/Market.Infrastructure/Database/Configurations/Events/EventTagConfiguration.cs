using Market.Domain.Entities.Events;

namespace Market.Infrastructure.Database.Configurations.Events;

public sealed class EventTagConfiguration : IEntityTypeConfiguration<EventTagEntity>
{
    //Cofiguration for the EventTagEntity, which represents the many-to-many relationship between Events and Tags in the database.
    public void Configure(EntityTypeBuilder<EventTagEntity> builder)
    {
        builder.ToTable("EventTags");

        builder.HasIndex(x => new { x.EventId, x.TagId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(x => x.Event)
            .WithMany(e => e.EventTags)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Tag)
            .WithMany()
            .HasForeignKey(x => x.TagId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}