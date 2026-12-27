using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;

namespace Market.Application.Modules.Checkout.Commands.Confirm;

public sealed class ConfirmCheckoutCommandHandler(
    IAppDbContext ctx,
    IQrCodeService qrService,
    IEmailSender emailSender,
    IAppCurrentUser currentUser) : IRequestHandler<ConfirmCheckoutCommand, ConfirmCheckoutCommandDto>
{
    public async Task<ConfirmCheckoutCommandDto> Handle(ConfirmCheckoutCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Authentication is required.");

        var order = await ctx.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.Tickets)
            .Include(x => x.Payments)
            .Include(x => x.User)
            .Include(x => x.Currency)
            .FirstOrDefaultAsync(x => x.PublicId == request.OrderPublicId && x.UserId == userId, ct);

        if (order is null)
            throw new MarketNotFoundException($"Order (PublicId={request.OrderPublicId}) was not found.");

        if (order.Status != OrderStatusType.Pending)
            throw new MarketBusinessRuleException("order.notPending", $"Order {order.OrderNumber} is not in Pending status.");

        var payment = order.Payments.FirstOrDefault()
            ?? throw new MarketNotFoundException($"No payment found for order {order.OrderNumber}.");

        var isSucceeded = string.Equals(request.PaymentStatus, "succeeded", StringComparison.OrdinalIgnoreCase);

        if (isSucceeded)
        {
            // Mark order as paid
            order.Status = OrderStatusType.Paid;
            order.PaidAtUtc = DateTime.UtcNow;

            // Mark payment as succeeded
            payment.Status = PaymentStatusType.Succeded;
            payment.ExternalReference = request.PaymentIntentId;
            payment.PaidAtUtc = DateTime.UtcNow;

            // Generate QR payloads for all tickets
            var tickets = new List<TicketConfirmationDto>();
            foreach (var item in order.Items)
            {
                foreach (var ticket in item.Tickets)
                {
                    var qrPayload = $"{{\"o\":\"{order.PublicId}\",\"t\":\"{ticket.PublicId}\",\"c\":\"{ticket.TicketCode}\"}}";
                    ticket.QrPayload = qrPayload;

                    var qrBase64 = await qrService.GenerateAsync(qrPayload, ct);

                    tickets.Add(new TicketConfirmationDto
                    {
                        TicketPublicId = ticket.PublicId,
                        TicketCode = ticket.TicketCode,
                        QrPayload = qrPayload,
                        QrCodeBase64 = qrBase64,
                        AttendeeName = ticket.AttendeeName,
                        AttendeeEmail = ticket.AttendeeEmail
                    });
                }
            }

            await ctx.SaveChangesAsync(ct);

            // Send confirmation email
            var userEmail = order.User?.Email ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(userEmail))
            {
                var subject = $"Order confirmation #{order.OrderNumber}";
                var body = BuildConfirmationEmail(order, tickets);
                await emailSender.SendAsync(userEmail, subject, body, ct);
            }

            return new ConfirmCheckoutCommandDto
            {
                OrderPublicId = order.PublicId,
                OrderNumber = order.OrderNumber,
                Status = order.Status.ToString(),
                TicketCount = tickets.Count,
                Tickets = tickets
            };
        }
        else
        {
            // Payment failed or canceled → keep order Pending, mark payment failed
            payment.Status = PaymentStatusType.Failed;
            await ctx.SaveChangesAsync(ct);

            return new ConfirmCheckoutCommandDto
            {
                OrderPublicId = order.PublicId,
                OrderNumber = order.OrderNumber,
                Status = order.Status.ToString(),
                TicketCount = 0,
                Tickets = new()
            };
        }
    }

    private static string BuildConfirmationEmail(OrderEntity order, List<TicketConfirmationDto> tickets)
    {
        var lines = tickets.Select(t =>
            $"<li>{t.AttendeeName} ({t.AttendeeEmail}) – Ticket: {t.TicketCode}</li>");

        return $@"
<html>
<body>
<h2>Order Confirmation #{order.OrderNumber}</h2>
<p>Thank you for your purchase!</p>
<p><strong>Total:</strong> {order.TotalInCurrency:F2} {order.Currency?.Code}</p>
<p><strong>Tickets:</strong></p>
<ul>{string.Join("", lines)}</ul>
<p>Please save your QR codes for entry at the event.</p>
</body>
</html>";
    }
}