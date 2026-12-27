namespace Market.Application.Abstractions;

/// <summary>
/// Generates QR code images for tickets.
/// A demo implementation is used in tests; swap in a real QR library (e.g. QRCoder) when needed.
/// </summary>
public interface IQrCodeService
{
    /// <summary>
    /// Generates a QR code PNG for the given payload.
    /// </summary>
    /// <returns>Base64-encoded PNG data (without data URI prefix).</returns>
    Task<string> GenerateAsync(string payload, CancellationToken ct = default);
}