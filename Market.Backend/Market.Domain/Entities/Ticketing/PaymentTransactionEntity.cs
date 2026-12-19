using Market.Domain.Common;
using Market.Domain.Entities.Finance;
using Market.Domain.Enums;

namespace Market.Domain.Entities.Ticketing;

public sealed class PaymentTransactionEntity : BaseEntity
{
    public Guid PublicId { get; set; } = Guid.NewGuid();

    public int OrderId { get; set; }
    public OrderEntity? Order { get; set; }

    public int CurrencyId { get; set; }
    public CurrencyEntity? Currency { get; set; }

    public decimal AppliedExchangeRate { get; set; }
    public decimal AmountInBam { get; set; }
    public decimal AmountInCurrency { get; set; }

    public string Provider { get; set; } = "DemoPay";
    public string? ExternalReference { get; set; }
    public PaymentStatusType Status { get; set; } = PaymentStatusType.Pending;
    public DateTime? PaidAtUtc { get; set; }

    public static class Constraints
    {
        public const int ProviderMaxLength = 50;
        public const int ExternalReferenceMaxLength = 100;
    }
}