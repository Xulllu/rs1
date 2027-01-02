using Market.Domain.Entities.System;

namespace Market.Infrastructure.Database.Configurations.System;

public sealed class NotificationConfiguration : IEntityTypeConfiguration<NotificationEntity>
{
    //cofig for notification entity
    public void Configure(EntityTypeBuilder<NotificationEntity> builder)
    {
        builder.ToTable("Notifications");

        builder.Property(x => x.PublicId)
            .HasDefaultValueSql("NEWID()")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(NotificationEntity.Constraints.TitleMaxLength);

        builder.Property(x => x.Message)
            .IsRequired()
            .HasMaxLength(NotificationEntity.Constraints.MessageMaxLength);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.RelatedEvent)
            .WithMany()
            .HasForeignKey(x => x.RelatedEventId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}