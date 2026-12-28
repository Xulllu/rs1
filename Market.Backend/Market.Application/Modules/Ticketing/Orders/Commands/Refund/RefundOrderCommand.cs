namespace Market.Application.Modules.Ticketing.Orders.Commands.Refund;

public sealed class RefundOrderCommand : IRequest<Unit>
{
    public required Guid OrderPublicId { get; init; }
}