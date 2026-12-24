namespace Market.Application.Modules.Events.TicketTypes.Commands.Delete;

public sealed class DeleteTicketTypeCommand : IRequest<Unit>
{
    public required Guid PublicId { get; init; }
}