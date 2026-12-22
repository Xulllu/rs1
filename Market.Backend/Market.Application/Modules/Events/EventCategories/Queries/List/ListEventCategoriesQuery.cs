namespace Market.Application.Modules.Events.EventCategories.Queries.List;

public sealed class ListEventCategoriesQuery : BasePagedQuery<ListEventCategoriesQueryDto>
{
    public string? Search { get; init; }
    public bool? OnlyEnabled { get; init; }
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
}