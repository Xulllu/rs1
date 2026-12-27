namespace Market.Application.Modules.Checkout.Queries.Calculate;

public sealed class CheckoutLineRequest
{
    public required Guid TicketTypePublicId { get; init; }
    public required int Quantity { get; init; }
}

public sealed class CalculateCheckoutQuery : IRequest<CalculateCheckoutQueryDto>
{
    public required List<CheckoutLineRequest> Lines { get; init; } = new();
    public required string CurrencyCode { get; init; }
}