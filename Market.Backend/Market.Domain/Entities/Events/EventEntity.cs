using Market.Domain.Common;
using Market.Domain.Entities.Geography;
using Market.Domain.Entities.Identity;
using Market.Domain.Enums;

namespace Market.Domain.Entities.Events;

public sealed class EventEntity : BaseEntity
{
    public Guid PublicId { get; set; } = Guid.NewGuid();

    public int OrganizerId { get; set; }
    public MarketUserEntity? Organizer { get; set; }

    public int CategoryId { get; set; }
    public EventCategoryEntity? Category { get; set; }

    public int? VenueId { get; set; }
    public VenueEntity? Venue { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? BannerImageUrl { get; set; }

    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }

    public bool IsOnline { get; set; }
    public string? OnlineMeetingUrl { get; set; }

    public EventStatusType Status { get; set; } = EventStatusType.Draft;
    public bool IsFeatured { get; set; }
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }

    public ICollection<TicketTypeEntity> TicketTypes { get; private set; } = new List<TicketTypeEntity>();
    public ICollection<EventTagEntity> EventTags { get; private set; } = new List<EventTagEntity>();
    public ICollection<EventFavoriteEntity> Favorites { get; private set; } = new List<EventFavoriteEntity>();
    public ICollection<EventReviewEntity> Reviews { get; private set; } = new List<EventReviewEntity>();

    public static class Constraints
    {
        public const int TitleMaxLength = 200;
        public const int SlugMaxLength = 220;
        public const int DescriptionMaxLength = 4000;
        public const int BannerImageUrlMaxLength = 500;
        public const int OnlineMeetingUrlMaxLength = 500;
    }

    public void RecalculateRating()
    {
        if (Reviews.Count == 0)
        {
            AverageRating = 0;
            ReviewCount = 0;
            return;
        }

        ReviewCount = Reviews.Count;
        AverageRating = Math.Round(Reviews.Average(r => (decimal)r.Rating), 2);
    }
}