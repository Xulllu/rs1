using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace Market.Application.Modules.Ticketing.Orders.Queries.GetReceipt;

public sealed class GetOrderReceiptQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, [FromKeyedServices("Receipt")] IReceiptPdfService pdfService)
    : IRequestHandler<GetOrderReceiptQuery, OrderReceiptResult>
{
    public async Task<OrderReceiptResult> Handle(GetOrderReceiptQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Authentication is required.");

        var order = await ctx.Orders
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Items)
            .ThenInclude(x => x.TicketType)
            .ThenInclude(x => x.Event)
            .Include(x => x.Items)
            .ThenInclude(x => x.Tickets)
            .Include(x => x.Currency)
            .FirstOrDefaultAsync(x => x.PublicId == request.OrderPublicId &&
                (x.UserId == userId || currentUser.IsAdmin), ct);

        if (order is null)
            throw new MarketNotFoundException($"Order (PublicId={request.OrderPublicId}) was not found.");

        var dto = new GetOrderReceiptQueryDto
        {
            OrderPublicId = order.PublicId,
            OrderNumber = order.OrderNumber,
            Status = order.Status.ToString(),
            CreatedAtUtc = order.CreatedAtUtc,
            CurrencyCode = order.Currency!.Code,
            TotalInBam = order.TotalInBam,
            TotalInCurrency = order.TotalInCurrency,
            BuyerEmail = order.User!.Email,
            BuyerName = $"{order.User.Firstname} {order.User.Lastname}".Trim(),
            Items = order.Items.Select(i => new OrderReceiptItemDto
            {
                TicketTypeName = i.TicketType!.Name,
                Quantity = i.Quantity,
                UnitPriceInBam = i.UnitPriceInBam,
                LineTotalInBam = i.LineTotalInBam,
                Tickets = i.Tickets.Select(t => new OrderReceiptTicketDto
                {
                    TicketCode = t.TicketCode,
                    AttendeeName = t.AttendeeName,
                    AttendeeEmail = t.AttendeeEmail,
                    Status = t.Status.ToString()
                }).ToList()
            }).ToList()
        };

        var pdfBytes = pdfService.Generate(dto);

        return new OrderReceiptResult
        {
            PdfBytes = pdfBytes,
            FileName = $"order-{order.OrderNumber}.pdf"
        };
    }
}