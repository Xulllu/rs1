namespace Market.Application.Modules.Checkout.Commands.Confirm;

public sealed class ConfirmCheckoutCommand : IRequest<ConfirmCheckoutCommandDto>
{
    public required Guid OrderPublicId { get; init; }
    public required string PaymentIntentId { get; init; }
    public required string PaymentStatus { get; init; } // "succeeded" | "failed" | "canceled"
}

public sealed class ConfirmCheckoutCommandDto
{
    public required Guid OrderPublicId { get; init; }
    public required string OrderNumber { get; init; }
    public required string Status { get; init; }
    public required int TicketCount { get; init; }
    public required List<TicketConfirmationDto> Tickets { get; init; } = new();
}

public sealed class TicketConfirmationDto
{
    public required Guid TicketPublicId { get; init; }
    public required string TicketCode { get; init; }
    public required string QrPayload { get; init; }
    public string? QrCodeBase64 { get; init; }
    public required string AttendeeName { get; init; }
    public required string AttendeeEmail { get; init; }
}