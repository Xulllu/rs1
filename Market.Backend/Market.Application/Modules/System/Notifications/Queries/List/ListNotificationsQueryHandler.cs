using Market.Domain.Entities.System;

namespace Market.Application.Modules.System.Notifications.Queries.List;

public sealed class ListNotificationsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListNotificationsQuery, PageResult<ListNotificationsQueryDto>>
{
    public async Task<PageResult<ListNotificationsQueryDto>> Handle(ListNotificationsQuery request, CancellationToken ct)
    {
        if (!currentUser.IsAuthenticated)
            throw new MarketUnauthorizedException("You must be logged in to view notifications.");

        IQueryable<NotificationEntity> q = ctx.Notifications
            .AsNoTracking()
            .Where(x => x.UserId == currentUser.UserId!.Value);

        if (request.OnlyUnread == true)
        {
            q = q.Where(x => !x.IsRead);
        }

        bool desc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        q = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "isread" => desc
                ? q.OrderByDescending(x => x.IsRead).ThenByDescending(x => x.CreatedAtUtc)
                : q.OrderBy(x => x.IsRead).ThenByDescending(x => x.CreatedAtUtc),
            "type" => desc
                ? q.OrderByDescending(x => x.Type).ThenByDescending(x => x.CreatedAtUtc)
                : q.OrderBy(x => x.Type).ThenByDescending(x => x.CreatedAtUtc),
            _ => desc
                ? q.OrderByDescending(x => x.CreatedAtUtc)
                : q.OrderBy(x => x.CreatedAtUtc)
        };

        // Left join to get RelatedEvent's PublicId (can't use ?. in Select expression tree)
        var projected = from n in q
                        join e in ctx.Events on n.RelatedEventId equals e.Id into gj
                        from e in gj.DefaultIfEmpty()
                        select new ListNotificationsQueryDto
                        {
                            Id = n.Id,
                            PublicId = n.PublicId,
                            Type = n.Type,
                            Title = n.Title,
                            Message = n.Message,
                            IsRead = n.IsRead,
                            ReadAtUtc = n.ReadAtUtc,
                            RelatedEventPublicId = e.PublicId,
                            CreatedAtUtc = n.CreatedAtUtc
                        };

        return await PageResult<ListNotificationsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}