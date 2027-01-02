using Market.Domain.Entities.Events;
using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace Market.Application.Modules.Ticketing.Orders.Queries.GetSalesReport;

public sealed class GetEventSalesReportQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, [FromKeyedServices("SalesReport")] ISalesReportPdfService pdfService)
    : IRequestHandler<GetEventSalesReportQuery, EventSalesReportResult>
{
    public async Task<EventSalesReportResult> Handle(GetEventSalesReportQuery request, CancellationToken ct)
    {
        if (!currentUser.IsAdmin && !currentUser.IsManager)
            throw new MarketForbiddenException("Only organizers and admins can view event sales reports.");

        var eventEntity = await ctx.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.PublicId == request.EventPublicId, ct);

        if (eventEntity is null)
            throw new MarketNotFoundException($"Event (PublicId={request.EventPublicId}) was not found.");

        IQueryable<OrderEntity> q = ctx.Orders
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Items)
            .ThenInclude(x => x.TicketType)
            .Include(x => x.Items)
            .ThenInclude(x => x.Tickets)
            .Where(x => x.Items.Any(i => i.TicketType!.EventId == eventEntity.Id));

        if (request.FromUtc is not null)
            q = q.Where(x => x.CreatedAtUtc >= request.FromUtc.Value);

        if (request.ToUtc is not null)
            q = q.Where(x => x.CreatedAtUtc <= request.ToUtc.Value);

        var orders = await q.ToListAsync(ct);

        var ticketTypeStats = orders
            .SelectMany(o => o.Items.Where(i => i.TicketType!.EventId == eventEntity.Id))
            .GroupBy(i => i.TicketType!.Name)
            .Select(g => new SalesReportTicketTypeDto
            {
                TicketTypeName = g.Key,
                QuantitySold = g.Sum(i => i.Quantity),
                RevenueInBam = g.Sum(i => i.LineTotalInBam)
            })
            .ToList();

        var orderDtos = orders.Select(o => new SalesReportOrderDto
        {
            OrderNumber = o.OrderNumber,
            BuyerEmail = o.User!.Email,
            Status = o.Status.ToString(),
            CreatedAtUtc = o.CreatedAtUtc,
            TotalInBam = o.TotalInBam,
            TicketCount = o.Items.Sum(i => i.Tickets.Count)
        }).ToList();

        var dto = new GetEventSalesReportQueryDto
        {
            EventPublicId = eventEntity.PublicId,
            EventTitle = eventEntity.Title,
            EventSlug = eventEntity.Slug,
            FromUtc = request.FromUtc,
            ToUtc = request.ToUtc,
            TotalOrders = orders.Count,
            TotalTicketsSold = orderDtos.Sum(o => o.TicketCount),
            TotalRevenueInBam = orders.Sum(o => o.TotalInBam),
            TicketTypes = ticketTypeStats,
            Orders = orderDtos
        };

        var pdfBytes = pdfService.Generate(dto);

        return new EventSalesReportResult
        {
            PdfBytes = pdfBytes,
            FileName = $"event-{eventEntity.Slug}-sales-report.pdf"
        };
    }
}