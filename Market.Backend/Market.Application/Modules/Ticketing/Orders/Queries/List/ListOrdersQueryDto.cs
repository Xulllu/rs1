namespace Market.Application.Modules.Ticketing.Orders.Queries.List;

public sealed class ListOrdersQueryDto
{
    public required Guid PublicId { get; init; }
    public required string OrderNumber { get; init; }
    public required string Status { get; init; }
    public required string CurrencyCode { get; init; }
    public required decimal TotalInBam { get; init; }
    public required decimal TotalInCurrency { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required int TicketCount { get; init; }
}