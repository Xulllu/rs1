namespace Market.Application.Modules.Ticketing.Orders.Queries.GetSalesReport;

public sealed class GetEventSalesReportQuery : IRequest<EventSalesReportResult>
{
    public required Guid EventPublicId { get; init; }
    public DateTime? FromUtc { get; init; }
    public DateTime? ToUtc { get; init; }
}

public sealed class EventSalesReportResult
{
    public required byte[] PdfBytes { get; init; }
    public required string FileName { get; init; }
}