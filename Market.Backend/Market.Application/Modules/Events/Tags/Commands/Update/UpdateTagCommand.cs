namespace Market.Application.Modules.Events.Tags.Commands.Update;

public sealed class UpdateTagCommand : IRequest<Unit>
{
    [JsonIgnore]
    public Guid PublicId { get; set; }

    public required string Name { get; init; }
    public string? Slug { get; init; }
}