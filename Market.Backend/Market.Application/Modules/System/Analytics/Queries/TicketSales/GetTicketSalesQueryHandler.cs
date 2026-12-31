using Market.Domain.Entities.Events;
using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;

namespace Market.Application.Modules.System.Analytics.Queries.TicketSales;

public sealed class GetTicketSalesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetTicketSalesQuery, GetTicketSalesQueryDto>
{
    public async Task<GetTicketSalesQueryDto> Handle(GetTicketSalesQuery request, CancellationToken ct)
    {
        if (!currentUser.IsAdmin && !currentUser.IsManager)
            throw new MarketForbiddenException("Only organizers and admins can view ticket sales analytics.");

        IQueryable<OrderEntity> q = ctx.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .ThenInclude(x => x.TicketType)
            .ThenInclude(x => x.Event)
            .Where(x => x.Status == OrderStatusType.Paid);

        if (request.FromUtc is not null)
            q = q.Where(x => x.CreatedAtUtc >= request.FromUtc.Value);

        if (request.ToUtc is not null)
            q = q.Where(x => x.CreatedAtUtc <= request.ToUtc.Value);

        if (request.EventId is not null)
            q = q.Where(x => x.Items.Any(i => i.TicketType!.EventId == request.EventId.Value));

        var orders = await q.ToListAsync(ct);

        var totalTicketsSold = orders.Sum(o => o.Items.Sum(i => i.Tickets.Count));
        var totalRevenueInBam = orders.Sum(o => o.TotalInBam);
        var totalPlatformFeeInBam = orders.Sum(o => o.PlatformFeeInBam);

        var byTicketType = orders
            .SelectMany(o => o.Items.Where(i => i.TicketType is not null))
            .GroupBy(i => i.TicketType!.Name)
            .Select(g => new TicketSalesByTypeDto
            {
                TicketTypeName = g.Key,
                QuantitySold = g.Sum(i => i.Quantity),
                RevenueInBam = g.Sum(i => i.LineTotalInBam)
            })
            .OrderByDescending(x => x.RevenueInBam)
            .ToList();

        var byOrderStatus = orders
            .GroupBy(x => x.Status.ToString())
            .Select(g => new TicketSalesByStatusDto
            {
                Status = g.Key,
                OrderCount = g.Count(),
                TicketCount = g.Sum(o => o.Items.Sum(i => i.Tickets.Count)),
                RevenueInBam = g.Sum(o => o.TotalInBam)
            })
            .OrderByDescending(x => x.RevenueInBam)
            .ToList();

        return new GetTicketSalesQueryDto
        {
            TotalOrders = orders.Count,
            TotalTicketsSold = totalTicketsSold,
            TotalRevenueInBam = totalRevenueInBam,
            TotalPlatformFeeInBam = totalPlatformFeeInBam,
            ByTicketType = byTicketType,
            ByOrderStatus = byOrderStatus
        };
    }
}