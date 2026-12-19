using Market.Domain.Common;
using Market.Domain.Entities.Events;
using Market.Domain.Entities.Identity;
using Market.Domain.Enums;

namespace Market.Domain.Entities.Ticketing;

public sealed class TicketEntity : BaseEntity
{
    public Guid PublicId { get; set; } = Guid.NewGuid();

    public int OrderItemId { get; set; }
    public OrderItemEntity? OrderItem { get; set; }

    public int TicketTypeId { get; set; }
    public TicketTypeEntity? TicketType { get; set; }

    public int EventId { get; set; }
    public EventEntity? Event { get; set; }

    public int UserId { get; set; }
    public MarketUserEntity? User { get; set; }

    public string TicketCode { get; set; } = string.Empty;
    public string QrPayload { get; set; } = string.Empty;

    public string AttendeeName { get; set; } = string.Empty;
    public string AttendeeEmail { get; set; } = string.Empty;

    public TicketStatusType Status { get; set; } = TicketStatusType.Active;
    public DateTime? CheckedInAtUtc { get; set; }

    public static class Constraints
    {
        public const int TicketCodeMaxLength = 40;
        public const int QrPayloadMaxLength = 256;
        public const int AttendeeNameMaxLength = 150;
        public const int AttendeeEmailMaxLength = 200;
    }
}