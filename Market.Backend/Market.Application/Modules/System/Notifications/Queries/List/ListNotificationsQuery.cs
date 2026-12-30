namespace Market.Application.Modules.System.Notifications.Queries.List;

public sealed class ListNotificationsQuery : BasePagedQuery<ListNotificationsQueryDto>
{
    public bool? OnlyUnread { get; init; }
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
}