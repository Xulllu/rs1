namespace Market.Application.Modules.Events.Tags.Queries.List;

public sealed class ListTagsQueryDto
{
    public required int Id { get; init; }
    public required Guid PublicId { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
}