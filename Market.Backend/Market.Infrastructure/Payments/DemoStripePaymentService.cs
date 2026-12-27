using Market.Application.Abstractions;

namespace Market.Infrastructure.Payments;

/// <summary>
/// Demo/test implementation of <see cref="IStripePaymentService"/>.
/// Generates fake PaymentIntent ids and client secrets so tests and local development
/// work without real Stripe keys. Replace with real Stripe.net integration when you have keys.
/// </summary>
public sealed class DemoStripePaymentService : IStripePaymentService
{
    private static int _counter;

    public Task<PaymentIntentResult> CreatePaymentIntentAsync(
        long amountInMinorUnits,
        string currency,
        IReadOnlyDictionary<string, string> metadata,
        CancellationToken ct = default)
    {
        var id = $"pi_demo_{Interlocked.Increment(ref _counter):D6}";
        var secret = $"{id}_secret_demo{Guid.NewGuid():N}";

        return Task.FromResult(new PaymentIntentResult(id, secret));
    }
}