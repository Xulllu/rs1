using Market.Domain.Entities.Ticketing;

namespace Market.Infrastructure.Database.Configurations.Ticketing;

public sealed class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    //Configuration for the orders of tickets
    //DatabaseConfiguration defaults all decimal collumns to (18,2), which is great for money ammounts,
    //but AppliedExchangeRate needs HasPresicion(18, 6) so rates like 1.234567 are not rounded!
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        builder.ToTable("Orders");

        builder.HasIndex(x => x.PublicId).IsUnique();

        builder.HasIndex(x => x.OrderNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.Property(x => x.OrderNumber)
            .IsRequired()
            .HasMaxLength(OrderEntity.Constraints.OrderNumberMaxLength);

        builder.Property(x => x.AppliedExchangeRate).HasPrecision(18, 6);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}