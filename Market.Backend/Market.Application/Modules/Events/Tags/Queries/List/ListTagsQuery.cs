namespace Market.Application.Modules.Events.Tags.Queries.List;

public sealed class ListTagsQuery : BasePagedQuery<ListTagsQueryDto>
{
    public string? Search { get; init; }
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
}