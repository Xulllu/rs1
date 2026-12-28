using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;

namespace Market.Application.Modules.Ticketing.Orders.Queries.List;

public sealed class ListOrdersQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListOrdersQuery, PageResult<ListOrdersQueryDto>>
{
    public async Task<PageResult<ListOrdersQueryDto>> Handle(ListOrdersQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Authentication is required.");

        IQueryable<OrderEntity> q = ctx.Orders
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = Enum.Parse<OrderStatusType>(request.Status.Trim(), ignoreCase: true);
            q = q.Where(x => x.Status == status);
        }

        if (request.FromUtc is not null)
            q = q.Where(x => x.CreatedAtUtc >= request.FromUtc.Value);

        if (request.ToUtc is not null)
            q = q.Where(x => x.CreatedAtUtc <= request.ToUtc.Value);

        bool desc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        q = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "ordernumber" => desc
                ? q.OrderByDescending(x => x.OrderNumber).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.OrderNumber).ThenBy(x => x.Id),
            "status" => desc
                ? q.OrderByDescending(x => x.Status).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.Status).ThenBy(x => x.Id),
            "totalinbam" => desc
                ? q.OrderByDescending(x => x.TotalInBam).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.TotalInBam).ThenBy(x => x.Id),
            "createdatutc" => desc
                ? q.OrderByDescending(x => x.CreatedAtUtc).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.CreatedAtUtc).ThenBy(x => x.Id),
            _ => desc
                ? q.OrderByDescending(x => x.CreatedAtUtc).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.CreatedAtUtc).ThenBy(x => x.Id)
        };

        var projected = q.Select(x => new ListOrdersQueryDto
        {
            PublicId = x.PublicId,
            OrderNumber = x.OrderNumber,
            Status = x.Status.ToString(),
            CurrencyCode = x.Currency!.Code,
            TotalInBam = x.TotalInBam,
            TotalInCurrency = x.TotalInCurrency,
            CreatedAtUtc = x.CreatedAtUtc,
            TicketCount = x.Items.Sum(i => i.Tickets.Count)
        });

        return await PageResult<ListOrdersQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}