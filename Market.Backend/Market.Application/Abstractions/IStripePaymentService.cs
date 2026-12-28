namespace Market.Application.Abstractions;

/// <summary>
/// Abstraction over Stripe PaymentIntent creation and refunds.
/// A demo implementation is used in tests; swap in real Stripe.net when you have Stripe keys.
/// </summary>
public interface IStripePaymentService
{
    /// <summary>
    /// Creates a PaymentIntent for the given amount and currency.
    /// </summary>
    /// <param name="amountInMinorUnits">Amount in the currency's smallest unit (e.g. cents for EUR, fenings for BAM).</param>
    /// <param name="currency">ISO currency code (lowercase, e.g. "bam", "eur").</param>
    /// <param name="metadata">Key-value pairs attached to the PaymentIntent (order number, etc.).</param>
    /// <returns>Stripe PaymentIntent id and client secret (used by frontend to confirm the payment).</returns>
    Task<PaymentIntentResult> CreatePaymentIntentAsync(
        long amountInMinorUnits,
        string currency,
        IReadOnlyDictionary<string, string> metadata,
        CancellationToken ct = default);

    /// <summary>
    /// Refunds a Stripe PaymentIntent by its external reference.
    /// </summary>
    Task<RefundResult> RefundAsync(
        string paymentIntentId,
        long amountInMinorUnits,
        CancellationToken ct = default);
}

/// <summary>
/// Result of creating a Stripe PaymentIntent.
/// </summary>
/// <param name="PaymentIntentId">Stripe PaymentIntent id (e.g. "pi_123...").</param>
/// <param name="ClientSecret">Client secret returned to the frontend (e.g. "pi_123_secret_abc...").</param>
public sealed record PaymentIntentResult(string PaymentIntentId, string ClientSecret);
/// <summary>
/// Result of a Stripe refund.
/// </summary>
/// <param name="RefundId">Stripe Refund id (e.g. "re_123...").</param>
/// <param name="Status">Stripe refund status (e.g. "succeeded").</param>
public sealed record RefundResult(string RefundId, string Status);