namespace Market.Application.Modules.System.Analytics.Queries.TicketSales;

public sealed class GetTicketSalesQuery : IRequest<GetTicketSalesQueryDto>
{
    public DateTime? FromUtc { get; init; }
    public DateTime? ToUtc { get; init; }
    public int? EventId { get; init; }
}