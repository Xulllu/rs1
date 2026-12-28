namespace Market.Application.Modules.Ticketing.Orders.Commands.Cancel;

public sealed class CancelOrderCommand : IRequest<Unit>
{
    public required Guid OrderPublicId { get; init; }
}