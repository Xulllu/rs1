using Market.Domain.Common;

namespace Market.Domain.Entities.Events;

public sealed class EventTagEntity : BaseEntity
{
    public int EventId { get; set; }
    public EventEntity? Event { get; set; }

    public int TagId { get; set; }
    public TagEntity? Tag { get; set; }
}