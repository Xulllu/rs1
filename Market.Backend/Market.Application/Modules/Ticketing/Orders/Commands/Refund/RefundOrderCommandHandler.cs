using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;

namespace Market.Application.Modules.Ticketing.Orders.Commands.Refund;

public sealed class RefundOrderHandler(IAppDbContext ctx, IStripePaymentService stripe, IAppCurrentUser currentUser)
    : IRequestHandler<RefundOrderCommand, Unit>
{
    public async Task<Unit> Handle(RefundOrderCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Authentication is required.");

        var order = await ctx.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.TicketType)
            .ThenInclude(x => x.Event)
            .Include(x => x.Items)
            .ThenInclude(x => x.Tickets)
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.PublicId == request.OrderPublicId && x.UserId == userId, ct);

        if (order is null)
            throw new MarketNotFoundException($"Order (PublicId={request.OrderPublicId}) was not found.");

        if (order.Status == OrderStatusType.Cancelled || order.Status == OrderStatusType.Refunded)
            throw new MarketBusinessRuleException("order.alreadyCancelledOrRefunded",
                $"Order {order.OrderNumber} is already {order.Status}.");

        if (order.Status != OrderStatusType.Paid)
            throw new MarketBusinessRuleException("order.notPaid",
                $"Order {order.OrderNumber} is not paid (status: {order.Status}).");

        // Enforce refund deadline
        var appSettings = await ctx.AppSettings.FirstOrDefaultAsync(ct);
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
                        $"Cannot refund order {order.OrderNumber}: event '{item.TicketType.Event.Title}' starts in {hoursUntilEvent:F1} hours, which is within the {deadlineHours}-hour refund deadline.");
            }
        }

        var payment = order.Payments.FirstOrDefault()
            ?? throw new MarketNotFoundException($"No payment found for order {order.OrderNumber}.");

        if (payment.Status != PaymentStatusType.Succeded)
            throw new MarketBusinessRuleException("payment.notSucceeded",
                $"Payment for order {order.OrderNumber} is not succeeded (status: {payment.Status}).");

        // Stripe refund
        var amountInMinorUnits = (long)Math.Round(order.TotalInCurrency * 100m, MidpointRounding.AwayFromZero);
        var refundResult = await stripe.RefundAsync(payment.ExternalReference ?? string.Empty, amountInMinorUnits, ct);

        // Refund ledger record (saving refund-time AppliedExchangeRate)
        var currency = await ctx.Currencies
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == order.CurrencyId, ct);

        var refund = new RefundEntity
        {
            OrderId = order.Id,
            PaymentTransactionId = payment.Id,
            RequestedByUserId = userId,
            CurrencyId = order.CurrencyId,
            AppliedExchangeRate = order.AppliedExchangeRate,
            AmountInBam = order.TotalInBam,
            AmountInCurrency = order.TotalInCurrency,
            Reason = "Customer requested whole-order refund",
            Status = RefundStatusType.Proccesed,
            ProcessedAtUtc = DateTime.UtcNow
        };

        ctx.Refunds.Add(refund);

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

            // Mark tickets as Refunded
            foreach (var ticket in item.Tickets)
            {
                ticket.Status = TicketStatusType.Refunded;
            }
        }

        order.Status = OrderStatusType.Refunded;
        payment.Status = PaymentStatusType.Failed; // or a Refunded status if you add one

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}