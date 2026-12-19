using Market.Domain.Common;
using Market.Domain.Entities.Events;

namespace Market.Domain.Entities.Ticketing;

public sealed class OrderItemEntity : BaseEntity
{
    public int OrderId { get; set; }
    public OrderEntity? Order { get; set; }

    public int TicketTypeId { get; set; }
    public TicketTypeEntity? TicketType { get; set; }

    public int Quantity { get; set; }
    public decimal UnitPriceInBam { get; set; }
    public decimal LineTotalInBam { get; set; }
    public ICollection<TicketEntity> Tickets { get; private set; } = new List<TicketEntity>();
}