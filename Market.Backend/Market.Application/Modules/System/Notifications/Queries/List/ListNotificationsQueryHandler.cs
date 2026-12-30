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

        var projected = q.Select(x => new ListNotificationsQueryDto
        {
            Id = x.Id,
            Type = x.Type,
            Title = x.Title,
            Message = x.Message,
            IsRead = x.IsRead,
            ReadAtUtc = x.ReadAtUtc,
            RelatedEventId = x.RelatedEventId,
            CreatedAtUtc = x.CreatedAtUtc
        });

        return await PageResult<ListNotificationsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}