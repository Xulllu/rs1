using Market.Domain.Common;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;
using Market.Domain.Enums;

namespace Market.Domain.Entities.Ticketing;

public sealed class RefundEntity : BaseEntity
{
    public Guid PublicId { get; set; } = Guid.NewGuid();

    public int OrderId { get; set; }
    public OrderEntity? Order { get; set; }

    public int PaymentTransactionId { get; set; }
    public PaymentTransactionEntity? PaymentTransaction { get; set; }

    public int RequestedByUserId { get; set; }
    public MarketUserEntity? RequestedByUser { get; set; }

    public int CurrencyId { get; set; }
    public CurrencyEntity? Currency { get; set; }

    public decimal AppliedExchangeRate { get; set; }
    public decimal AmountInBam { get; set; }
    public decimal AmountInCurrency { get; set; }

    public string Reason { get; set; } = string.Empty;
    public RefundStatusType Status { get; set; } = RefundStatusType.Requested;
    public DateTime? ProcessedAtUtc { get; set; }

    public static class Constraints
    {
        public const int ReasonMaxLength = 500;
    }
}