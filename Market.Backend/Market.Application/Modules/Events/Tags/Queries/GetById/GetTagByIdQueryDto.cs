namespace Market.Application.Modules.Events.Tags.Queries.GetById;

public sealed class GetTagByIdQueryDto
{
    public required int Id { get; init; }
    public required Guid PublicId { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
}