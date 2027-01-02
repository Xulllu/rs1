namespace Market.Application.Modules.Events.Tags.Commands.Delete;

public sealed class DeleteTagCommand : IRequest<Unit>
{
    public required Guid PublicId { get; init; }
}