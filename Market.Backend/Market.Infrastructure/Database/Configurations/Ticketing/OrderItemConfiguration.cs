using Market.Domain.Entities.Ticketing;

namespace Market.Infrastructure.Database.Configurations.Ticketing;

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItemEntity>
{
    //congig for OrderItemEntity
    public void Configure(EntityTypeBuilder<OrderItemEntity> builder)
    {
        builder.ToTable("OrderItems");

        builder.HasOne(x => x.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TicketType)
            .WithMany()
            .HasForeignKey(x => x.TicketTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}