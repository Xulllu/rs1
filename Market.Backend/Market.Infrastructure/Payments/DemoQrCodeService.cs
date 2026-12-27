using Market.Application.Abstractions;

namespace Market.Infrastructure.Payments;

/// <summary>
/// Demo implementation of <see cref="IQrCodeService"/>.
/// Returns a deterministic base64 placeholder so tests and local dev work without a QR library.
/// </summary>
public sealed class DemoQrCodeService : IQrCodeService
{
    public Task<string> GenerateAsync(string payload, CancellationToken ct = default)
    {
        // Deterministic placeholder: base64 of the payload itself (not a real QR image).
        var bytes = System.Text.Encoding.UTF8.GetBytes(payload);
        var base64 = Convert.ToBase64String(bytes);
        return Task.FromResult(base64);
    }
}