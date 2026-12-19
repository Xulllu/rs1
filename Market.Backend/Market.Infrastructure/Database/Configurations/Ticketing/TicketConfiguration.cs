using Market.Domain.Entities.Ticketing;

namespace Market.Infrastructure.Database.Configurations.Ticketing;

public sealed class TicketConfiguration : IEntityTypeConfiguration<TicketEntity>
{
    //config for TicketEntity
    public void Configure(EntityTypeBuilder<TicketEntity> builder)
    {
        builder.ToTable("Tickets");

        builder.HasIndex(x => x.PublicId).IsUnique();

        builder.HasIndex(x => x.TicketCode)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.Property(x => x.TicketCode)
            .IsRequired()
            .HasMaxLength(TicketEntity.Constraints.TicketCodeMaxLength);

        builder.Property(x => x.QrPayload)
            .IsRequired()
            .HasMaxLength(TicketEntity.Constraints.QrPayloadMaxLength);

        builder.Property(x => x.AttendeeName)
            .IsRequired()
            .HasMaxLength(TicketEntity.Constraints.AttendeeNameMaxLength);

        builder.Property(x => x.AttendeeEmail)
            .IsRequired()
            .HasMaxLength(TicketEntity.Constraints.AttendeeEmailMaxLength);

        builder.HasOne(x => x.OrderItem)
            .WithMany(oi => oi.Tickets)
            .HasForeignKey(x => x.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TicketType)
            .WithMany()
            .HasForeignKey(x => x.TicketTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Event)
            .WithMany()
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Tickets)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}