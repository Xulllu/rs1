namespace Market.Application.Modules.Events.Tags.Commands.Create;

public sealed class CreateTagCommand : IRequest<Guid>
{
    public required string Name { get; init; }
    public string? Slug { get; init; }
}