namespace Market.Application.Modules.System.Analytics.Queries.TicketSales;

public sealed class GetTicketSalesQueryDto
{
    public required int TotalOrders { get; init; }
    public required int TotalTicketsSold { get; init; }
    public required decimal TotalRevenueInBam { get; init; }
    public required decimal TotalPlatformFeeInBam { get; init; }
    public required List<TicketSalesByTypeDto> ByTicketType { get; init; } = [];
    public required List<TicketSalesByStatusDto> ByOrderStatus { get; init; } = [];
}

public sealed class TicketSalesByTypeDto
{
    public required string TicketTypeName { get; init; }
    public required int QuantitySold { get; init; }
    public required decimal RevenueInBam { get; init; }
}

public sealed class TicketSalesByStatusDto
{
    public required string Status { get; init; }
    public required int OrderCount { get; init; }
    public required int TicketCount { get; init; }
    public required decimal RevenueInBam { get; init; }
}