using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;

namespace Market.Application.Modules.System.Analytics.Queries.RevenueByCurrency;

public sealed class GetRevenueByCurrencyQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetRevenueByCurrencyQuery, GetRevenueByCurrencyQueryDto>
{
    public async Task<GetRevenueByCurrencyQueryDto> Handle(GetRevenueByCurrencyQuery request, CancellationToken ct)
    {
        if (!currentUser.IsAdmin && !currentUser.IsManager)
            throw new MarketForbiddenException("Only organizers and admins can view revenue analytics.");

        IQueryable<OrderEntity> q = ctx.Orders
            .AsNoTracking()
            .Include(x => x.Currency)
            .Where(x => x.Status == OrderStatusType.Paid);

        if (request.FromUtc is not null)
            q = q.Where(x => x.CreatedAtUtc >= request.FromUtc.Value);

        if (request.ToUtc is not null)
            q = q.Where(x => x.CreatedAtUtc <= request.ToUtc.Value);

        var items = await q
            .GroupBy(x => x.Currency!.Code)
            .Select(g => new RevenueByCurrencyItemDto
            {
                CurrencyCode = g.Key,
                OrderCount = g.Count(),
                TotalInCurrency = g.Sum(x => x.TotalInCurrency),
                TotalInBam = g.Sum(x => x.TotalInBam)
            })
            .OrderByDescending(x => x.TotalInBam)
            .ToListAsync(ct);

        return new GetRevenueByCurrencyQueryDto
        {
            Items = items,
            TotalRevenueInBam = items.Sum(x => x.TotalInBam)
        };
    }
}