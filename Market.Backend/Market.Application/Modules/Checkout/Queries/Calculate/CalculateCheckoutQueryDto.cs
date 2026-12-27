namespace Market.Application.Modules.Checkout.Queries.Calculate;

public sealed class CalculateCheckoutQueryDto
{
    public required List<CheckoutLineDto> Lines { get; init; }
    public required decimal SubtotalInBam { get; init; }
    public required decimal PlatformFeePercent { get; init; }
    public required decimal PlatformFeeInBam { get; init; }
    public required decimal TotalInBam { get; init; }
    public required string CurrencyCode { get; init; }
    public required decimal AppliedExchangeRate { get; init; }
    public required decimal TotalInCurrency { get; init; }
    public required DateTime RateDateUtc { get; init; }
}

public sealed class CheckoutLineDto
{
    public required Guid TicketTypePublicId { get; init; }
    public required string TicketTypeName { get; init; }
    public required int Quantity { get; init; }
    public required decimal UnitPriceInBam { get; init; }
    public required decimal LineTotalInBam { get; init; }
}