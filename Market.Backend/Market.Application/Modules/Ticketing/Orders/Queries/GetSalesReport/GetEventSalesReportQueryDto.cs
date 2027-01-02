namespace Market.Application.Modules.Ticketing.Orders.Queries.GetSalesReport;

public sealed class GetEventSalesReportQueryDto
{
    public required Guid EventPublicId { get; init; }
    public required string EventTitle { get; init; }
    public required string EventSlug { get; init; }
    public required DateTime? FromUtc { get; init; }
    public required DateTime? ToUtc { get; init; }
    public required int TotalOrders { get; init; }
    public required int TotalTicketsSold { get; init; }
    public required decimal TotalRevenueInBam { get; init; }
    public required List<SalesReportTicketTypeDto> TicketTypes { get; init; } = [];
    public required List<SalesReportOrderDto> Orders { get; init; } = [];
}

public sealed class SalesReportTicketTypeDto
{
    public required string TicketTypeName { get; init; }
    public required int QuantitySold { get; init; }
    public required decimal RevenueInBam { get; init; }
}

public sealed class SalesReportOrderDto
{
    public required string OrderNumber { get; init; }
    public required string BuyerEmail { get; init; }
    public required string Status { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required decimal TotalInBam { get; init; }
    public required int TicketCount { get; init; }
}