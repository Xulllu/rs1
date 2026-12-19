using Market.Domain.Common;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;
using Market.Domain.Enums;

namespace Market.Domain.Entities.Ticketing;

public sealed class OrderEntity : BaseEntity
{
    public Guid PublicId { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;

    public int UserId { get; set; }
    public MarketUserEntity? User { get; set; }

    public int CurrencyId { get; set; }
    public CurrencyEntity? Currency { get; set; }

    public decimal AppliedExchangeRate { get; set; }
    public decimal SubtotalInBam { get; set; }
    public decimal PlatformFeeInBam { get; set; }
    public decimal TotalInBam { get; set; }
    public decimal TotalInCurrency { get; set; }

    public OrderStatusType Status { get; set; } = OrderStatusType.Pending;
    public DateTime? PaidAtUtc { get; set; }
    public DateTime? ReminderSentAtUtc { get; set; }

    public ICollection<OrderItemEntity> Items { get; private set; } = new List<OrderItemEntity>();
    public ICollection<PaymentTransactionEntity> Payments { get; private set; } = new List<PaymentTransactionEntity>();
    public ICollection<RefundEntity> Refunds { get; private set; } = new List<RefundEntity>();

    public static class Constraints
    {
        public const int OrderNumberMaxLength = 32;
    }
}