using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;

namespace Market.Application.Modules.Checkout.Commands.CreatePaymentIntent;

public sealed class CreatePaymentIntentCommandHandler(
    IAppDbContext ctx,
    IStripePaymentService stripeService,
    IAppCurrentUser currentUser) : IRequestHandler<CreatePaymentIntentCommand, PaymentIntentResult>
{
    public async Task<PaymentIntentResult> Handle(CreatePaymentIntentCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Authentication is required.");

        var order = await ctx.Orders
            .Include(x => x.Payments)
            .Include(x => x.Currency)
            .FirstOrDefaultAsync(x => x.PublicId == request.OrderPublicId && x.UserId == userId, ct);

        if (order is null)
            throw new MarketNotFoundException($"Order (PublicId={request.OrderPublicId}) was not found.");

        if (order.Status != OrderStatusType.Pending)
            throw new MarketBusinessRuleException("order.notPending", $"Order {order.OrderNumber} is not in Pending status.");

        // Minor units: BAM uses 2 decimal places (fenings), EUR uses 2 (cents).
        // For simplicity we assume 2 decimal places for all currencies here.
        var amountInMinorUnits = (long)Math.Round(order.TotalInCurrency * 100m, MidpointRounding.AwayFromZero);

        var metadata = new Dictionary<string, string>
        {
            ["order_number"] = order.OrderNumber,
            ["order_id"] = order.Id.ToString(),
            ["user_id"] = order.UserId.ToString()
        };

        var result = await stripeService.CreatePaymentIntentAsync(
            amountInMinorUnits,
            order.Currency!.Code.ToLowerInvariant(),
            metadata,
            ct);

        // Store the Stripe PaymentIntent id as ExternalReference so we can match webhook events later.
        var existingPayment = order.Payments.FirstOrDefault();
        if (existingPayment is not null)
        {
            existingPayment.ExternalReference = result.PaymentIntentId;
            existingPayment.AmountInBam = order.TotalInBam;
            existingPayment.AmountInCurrency = order.TotalInCurrency;
            await ctx.SaveChangesAsync(ct);
        }

        return result;
    }
}