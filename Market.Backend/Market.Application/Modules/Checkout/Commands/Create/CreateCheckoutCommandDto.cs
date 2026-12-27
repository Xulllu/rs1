namespace Market.Application.Modules.Checkout.Commands.Create;

public sealed class CreateCheckoutCommandDto
{
    public required Guid OrderPublicId { get; init; }
    public required string OrderNumber { get; init; }
    public required decimal SubtotalInBam { get; init; }
    public required decimal PlatformFeeInBam { get; init; }
    public required decimal TotalInBam { get; init; }
    public required string CurrencyCode { get; init; }
    public required decimal AppliedExchangeRate { get; init; }
    public required decimal TotalInCurrency { get; init; }
    public required string Status { get; init; }
    public required Guid PaymentPublicId { get; init; }
    public string? ClientSecret { get; init; } // set by Stripe in Part C
}