using Market.Domain.Entities.Events;

namespace Market.Infrastructure.Database.Configurations.Events;

public sealed class EventReviewConfiguration : IEntityTypeConfiguration<EventReviewEntity>
{
    //configuration for the EventReviewEntity.
    public void Configure(EntityTypeBuilder<EventReviewEntity> builder)
    {
        builder.ToTable("EventReviews");

        builder.HasIndex(x => new { x.EventId, x.UserId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.Property(x => x.Comment)
            .HasMaxLength(EventReviewEntity.Constraints.CommentMaxLength);

        builder.HasOne(x => x.Event)
            .WithMany(e => e.Reviews)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Reviews)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}