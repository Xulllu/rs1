namespace Market.Application.Modules.Checkout.Commands.CreatePaymentIntent;

public sealed class CreatePaymentIntentCommand : IRequest<PaymentIntentResult>
{
    public required Guid OrderPublicId { get; init; }
}