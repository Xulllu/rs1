namespace Market.Application.Modules.Ticketing.Orders.Queries.GetReceipt;

public sealed class GetOrderReceiptQueryDto
{
    public Guid OrderPublicId { get; init; }
    public string OrderNumber { get; init; }
    public string Status { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public string CurrencyCode { get; init; }
    public decimal TotalInBam { get; init; }
    public decimal TotalInCurrency { get; init; }
    public string BuyerEmail { get; init; }
    public string BuyerName { get; init; }
    public List<OrderReceiptItemDto> Items { get; init; } = [];
}

public sealed class OrderReceiptItemDto
{
    public string TicketTypeName { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPriceInBam { get; init; }
    public decimal LineTotalInBam { get; init; }
    public List<OrderReceiptTicketDto> Tickets { get; init; } = [];
}

public sealed class OrderReceiptTicketDto
{
    public string TicketCode { get; init; }
    public string AttendeeName { get; init; }
    public string AttendeeEmail { get; init; }
    public string Status { get; init; }
}