using Market.Domain.Entities.Events;
using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;

namespace Market.Application.Modules.System.Analytics.Queries.RevenueByCategory;

public sealed class GetRevenueByCategoryQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetRevenueByCategoryQuery, GetRevenueByCategoryQueryDto>
{
    public async Task<GetRevenueByCategoryQueryDto> Handle(GetRevenueByCategoryQuery request, CancellationToken ct)
    {
        if (!currentUser.IsAdmin && !currentUser.IsManager)
            throw new MarketForbiddenException("Only organizers and admins can view revenue analytics.");

        IQueryable<OrderEntity> q = ctx.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .ThenInclude(x => x.TicketType)
            .ThenInclude(x => x.Event)
            .ThenInclude(x => x.Category)
            .Where(x => x.Status == OrderStatusType.Paid);

        if (request.FromUtc is not null)
            q = q.Where(x => x.CreatedAtUtc >= request.FromUtc.Value);

        if (request.ToUtc is not null)
            q = q.Where(x => x.CreatedAtUtc <= request.ToUtc.Value);

        var items = await q
            .SelectMany(o => o.Items
                .Where(i => i.TicketType != null
                         && i.TicketType.Event != null
                         && i.TicketType.Event.Category != null)
                .Select(i => new
                {
                    i.TicketType!.Event.CategoryId,
                    i.TicketType!.Event.Category!.Name,
                    i.TicketType!.Event.Category!.Slug,
                    OrderId = o.Id,
                    i.Quantity,
                    i.LineTotalInBam
                }))
            .GroupBy(x => new { x.CategoryId, x.Name, x.Slug })
            .Select(g => new RevenueByCategoryItemDto
            {
                CategoryId = g.Key.CategoryId,
                CategoryName = g.Key.Name,
                CategorySlug = g.Key.Slug,
                OrderCount = g.Select(x => x.OrderId).Distinct().Count(),
                TicketCount = g.Sum(x => x.Quantity),
                RevenueInBam = g.Sum(x => x.LineTotalInBam)
            })
            .OrderByDescending(x => x.RevenueInBam)
            .ToListAsync(ct);

        return new GetRevenueByCategoryQueryDto
        {
            Items = items,
            TotalRevenueInBam = items.Sum(x => x.RevenueInBam)
        };
    }
}