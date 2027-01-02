namespace Market.Application.Modules.Events.EventCategories.Queries.GetById;

public sealed class GetEventCategoryByIdQueryDto
{
    public required int Id { get; init; }
    public required Guid PublicId { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? IconName { get; init; }
    public required bool IsEnabled { get; init; }
}