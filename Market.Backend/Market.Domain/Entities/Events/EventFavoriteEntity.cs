using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Events;

public sealed class EventFavoriteEntity : BaseEntity
{
    public int UserId { get; set; }
    public MarketUserEntity? User { get; set; }

    public int EventId { get; set; }
    public EventEntity? Event { get; set; }
}