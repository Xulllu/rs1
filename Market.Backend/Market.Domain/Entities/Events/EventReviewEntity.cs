using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Events;

public sealed class EventReviewEntity : BaseEntity
{
    public int EventId { get; set; }
    public EventEntity? Event { get; set; }

    public int UserId { get; set; }
    public MarketUserEntity? User { get; set; }

    public int Rating { get; set; }
    public string? Comment { get; set; }

    public static class Constraints
    {
        public const int MinRating = 1;
        public const int MaxRating = 5;
        public const int CommentMaxLength = 1500;
    }
}