using Market.Domain.Entities.Ticketing;

namespace Market.Infrastructure.Database.Configurations.Ticketing;

public sealed class RefundConfiguration : IEntityTypeConfiguration<RefundEntity>
{
    //config for RefundEntity
    public void Configure(EntityTypeBuilder<RefundEntity> builder)
    {
        builder.ToTable("Refunds");

        builder.HasIndex(x => x.PublicId).IsUnique();

        builder.Property(x => x.AppliedExchangeRate).HasPrecision(18, 6);

        builder.Property(x => x.Reason)
            .IsRequired()
            .HasMaxLength(RefundEntity.Constraints.ReasonMaxLength);

        builder.HasOne(x => x.Order)
            .WithMany(o => o.Refunds)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PaymentTransaction)
            .WithMany()
            .HasForeignKey(x => x.PaymentTransactionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.RequestedByUser)
            .WithMany()
            .HasForeignKey(x => x.RequestedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}