namespace Market.Application.Modules.Events.Events.Commands.Delete;

public sealed class DeleteEventCommand : IRequest<Unit>
{
    public required Guid PublicId { get; init; }
}