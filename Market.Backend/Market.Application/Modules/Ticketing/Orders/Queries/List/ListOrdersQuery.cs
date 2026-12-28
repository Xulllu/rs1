namespace Market.Application.Modules.Ticketing.Orders.Queries.List;

public sealed class ListOrdersQuery : BasePagedQuery<ListOrdersQueryDto>
{
    public string? Status { get; init; }
    public DateTime? FromUtc { get; init; }
    public DateTime? ToUtc { get; init; }
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
}