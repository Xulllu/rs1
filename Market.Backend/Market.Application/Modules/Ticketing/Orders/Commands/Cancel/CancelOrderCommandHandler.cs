using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;

namespace Market.Application.Modules.Ticketing.Orders.Commands.Cancel;

public sealed class CancelOrderCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CancelOrderCommand, Unit>
{
    public async Task<Unit> Handle(CancelOrderCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Authentication is required.");

        var order = await ctx.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.TicketType)
            .ThenInclude(x => x.Event)
            .Include(x => x.Items)
            .ThenInclude(x => x.Tickets)
            .FirstOrDefaultAsync(x => x.PublicId == request.OrderPublicId && x.UserId == userId, ct);

        if (order is null)
            throw new MarketNotFoundException($"Order (PublicId={request.OrderPublicId}) was not found.");

        if (order.Status == OrderStatusType.Cancelled || order.Status == OrderStatusType.Refunded)
            throw new MarketBusinessRuleException("order.alreadyCancelled",
                $"Order {order.OrderNumber} is already {order.Status}.");

        // Enforce refund deadline: cannot cancel if any event starts within RefundDeadlineHoursBeforeEvent
        var appSettings = await ctx.AppSettings
            .FirstOrDefaultAsync(ct);

        if (appSettings is null)
            throw new MarketNotFoundException("App settings are not configured.");

        var deadlineHours = appSettings.RefundDeadlineHoursBeforeEvent;
        var now = DateTime.UtcNow;

        foreach (var item in order.Items)
        {
            var eventStart = item.TicketType?.Event?.StartUtc;
            if (eventStart is not null)
            {
                var hoursUntilEvent = (eventStart.Value - now).TotalHours;
                if (hoursUntilEvent <= deadlineHours)
                    throw new MarketConflictException(
                        $"Cannot cancel order {order.OrderNumber}: event '{item.TicketType.Event.Title}' starts in {hoursUntilEvent:F1} hours, which is within the {deadlineHours}-hour refund deadline.");
            }
        }

        // Release ticket inventory
        foreach (var item in order.Items)
        {
            var ticketType = item.TicketType;
            if (ticketType is not null)
            {
                ticketType.SoldQuantity -= item.Quantity;
                if (ticketType.SoldQuantity < 0)
                    ticketType.SoldQuantity = 0;
            }

            // Cancel tickets
            foreach (var ticket in item.Tickets)
            {
                ticket.Status = TicketStatusType.Cancelled;
            }
        }

        order.Status = OrderStatusType.Cancelled;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}