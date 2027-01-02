using Market.Domain.Common;
using Market.Domain.Entities.Events;
using Market.Domain.Entities.Identity;
using Market.Domain.Enums;

namespace Market.Domain.Entities.System;

public sealed class NotificationEntity : BaseEntity
{
    public Guid PublicId { get; set; }
    public int UserId { get; set; }
    public MarketUserEntity? User { get; set; }

    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }
    public DateTime? ReadAtUtc { get; set; }

    public int? RelatedEventId { get; set; }
    public EventEntity? RelatedEvent { get; set; }

    public static class Constraints
    {
        public const int TitleMaxLength = 150;
        public const int MessageMaxLength = 1000;
    }
}