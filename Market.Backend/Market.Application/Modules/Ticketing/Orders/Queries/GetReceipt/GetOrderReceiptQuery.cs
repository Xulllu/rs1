namespace Market.Application.Modules.Ticketing.Orders.Queries.GetReceipt;

public sealed class GetOrderReceiptQuery : IRequest<OrderReceiptResult>
{
    public required Guid OrderPublicId { get; init; }
}

public sealed class OrderReceiptResult
{
    public required byte[] PdfBytes { get; init; }
    public required string FileName { get; init; }
}