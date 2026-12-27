namespace Market.Application.Modules.Checkout.Commands.Create;

public sealed class AttendeeRequest
{
    public required string Name { get; init; }
    public required string Email { get; init; }
}

public sealed class CheckoutLineRequest
{
    public required Guid TicketTypePublicId { get; init; }
    public required int Quantity { get; init; }
    public required List<AttendeeRequest> Attendees { get; init; } = new();
}

public sealed class CreateCheckoutCommand : IRequest<CreateCheckoutCommandDto>
{
    public required List<CheckoutLineRequest> Lines { get; init; } = new();
    public required string CurrencyCode { get; init; }
}