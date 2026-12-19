using Market.Domain.Entities.Events;

namespace Market.Infrastructure.Database.Configurations.Events;

public sealed class EventFavoriteConfiguration : IEntityTypeConfiguration<EventFavoriteEntity>
{
    // Configure the EventFavoriteEntity
    public void Configure(EntityTypeBuilder<EventFavoriteEntity> builder)
    {
        builder.ToTable("EventFavorites");

        builder.HasIndex(x => new { x.UserId, x.EventId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(x => x.User)
            .WithMany(u => u.FavoriteEvents)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Event)
            .WithMany(e => e.Favorites)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}