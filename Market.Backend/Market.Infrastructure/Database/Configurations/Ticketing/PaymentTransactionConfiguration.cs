using Market.Domain.Entities.Ticketing;

namespace Market.Infrastructure.Database.Configurations.Ticketing;

public sealed class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransactionEntity>
{
    //config for PaymentTransactionEntity
    public void Configure(EntityTypeBuilder<PaymentTransactionEntity> builder)
    {
        builder.ToTable("PaymentTransactions");

        builder.HasIndex(x => x.PublicId).IsUnique();

        builder.Property(x => x.AppliedExchangeRate).HasPrecision(18, 6);

        builder.Property(x => x.Provider)
            .IsRequired()
            .HasMaxLength(PaymentTransactionEntity.Constraints.ProviderMaxLength);

        builder.Property(x => x.ExternalReference)
            .HasMaxLength(PaymentTransactionEntity.Constraints.ExternalReferenceMaxLength);

        builder.HasOne(x => x.Order)
            .WithMany(o => o.Payments)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}