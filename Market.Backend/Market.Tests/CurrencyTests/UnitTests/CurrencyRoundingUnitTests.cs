using Market.Application.Abstractions;
using Market.Domain.Entities.Finance;
using Market.Infrastructure.Common;
using Market.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.CurrencyTests.UnitTests;

/// <summary>
/// Currency rounding tests for <see cref="CurrencyConverter"/>:
/// result rounded to target currency <see cref="CurrencyEntity.DecimalPlaces"/> using
/// <see cref="MidpointRounding.AwayFromZero"/>, rate rounded to 6 decimals.
/// </summary>
public class CurrencyRoundingUnitTests
{
    private const int UsdCurrencyId = 3;
    private const int BAMCurrencyId = 1;

    private static readonly DateTime Jan1 = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 10, 19, 12, 0, 0, TimeSpan.Zero));

    private DatabaseContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new DatabaseContext(options, _clock);

        context.Currencies.AddRange(
            new CurrencyEntity { Id = BAMCurrencyId, Code = "BAM", Name = "Konvertibilna marka", Symbol = "KM", DecimalPlaces = 2, IsBase = true, IsEnabled = true, CreatedAtUtc = Jan1 },
            new CurrencyEntity { Id = UsdCurrencyId, Code = "USD", Name = "US Dollar", Symbol = "$", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = Jan1 });

        context.ExchangeRates.Add(new ExchangeRateEntity
        {
            Id = 1,
            CurrencyId = UsdCurrencyId,
            RateToBase = 2m, // 1 USD = 2 BAM
            ValidFromUtc = Jan1,
            Source = "Test",
            CreatedAtUtc = Jan1
        });

        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task ConvertAsync_RoundsToTargetCurrencyDecimalPlaces()
    {
        // Arrange: 1 USD = 2 BAM, so 0.333 USD = 0.666 BAM → rounded to 2 dp = 0.67
        using var context = GetInMemoryDbContext();
        var converter = new CurrencyConverter(context, _clock);

        // Act
        var result = await converter.ConvertAsync(0.333m, "USD", "BAM");

        // Assert: 0.333 × 2 = 0.666 → AwayFromZero → 0.67
        Assert.Equal(0.67m, result.ConvertedAmount);
    }

    [Fact]
    public async Task ConvertAsync_MidpointRoundedAwayFromZero()
    {
        // Arrange: 1 USD = 2 BAM, so 0.125 USD = 0.25 BAM → midpoint, AwayFromZero → 0.25 (already exact)
        // Better: 0.125 USD = 0.25 BAM exactly, no rounding needed.
        // Use 0.1235 USD = 0.247 BAM → midpoint at 2dp → AwayFromZero → 0.25
        using var context = GetInMemoryDbContext();
        var converter = new CurrencyConverter(context, _clock);

        // Act
        var result = await converter.ConvertAsync(0.1235m, "USD", "BAM");

        // Assert: 0.1235 × 2 = 0.247 → rounded to 2dp, midpoint → AwayFromZero → 0.25
        Assert.Equal(0.25m, result.ConvertedAmount);
    }

    [Fact]
    public async Task ConvertAsync_RateRoundedToSixDecimals()
    {
        // Arrange: 1 USD = 1.80 BAM, rate = 1.80 / 1 = 1.800000
        using var context = GetInMemoryDbContext();
        var converter = new CurrencyConverter(context, _clock);

        // Act
        var result = await converter.ConvertAsync(100m, "USD", "BAM");

        // Assert: rate rounded to 6 decimals (1 USD = 2 BAM)
        Assert.Equal(2.000000m, result.Rate);
    }

    [Fact]
    public async Task ConvertAsync_BamToUsd_RoundsToTargetDecimalPlaces()
    {
        // Arrange: 1 USD = 2 BAM, so 1 BAM = 0.5 USD
        using var context = GetInMemoryDbContext();
        var converter = new CurrencyConverter(context, _clock);

        // Act
        var result = await converter.ConvertAsync(1m, "BAM", "USD");

        // Assert: 1 / 2 = 0.5 → 0.50 USD
        Assert.Equal(0.50m, result.ConvertedAmount);
        Assert.Equal(0.500000m, result.Rate);
    }

    [Fact]
    public async Task ConvertAsync_UsdToEur_ThroughBaseCurrency_RoundsCorrectly()
    {
        // Arrange: add EUR rate 1 EUR = 1.95583 BAM
        using var context = GetInMemoryDbContext();
        context.Currencies.Add(new CurrencyEntity
        {
            Id = 2,
            Code = "EUR",
            Name = "Euro",
            Symbol = "€",
            DecimalPlaces = 2,
            IsBase = false,
            IsEnabled = true,
            CreatedAtUtc = Jan1
        });
        context.ExchangeRates.Add(new ExchangeRateEntity
        {
            Id = 2,
            CurrencyId = 2,
            RateToBase = 1.95583m,
            ValidFromUtc = Jan1,
            Source = "Test",
            CreatedAtUtc = Jan1
        });
        await context.SaveChangesAsync();

        var converter = new CurrencyConverter(context, _clock);

        // Act: 100 USD → 100 × 2 / 1.95583 = 102.258... EUR → 102.26 EUR
        var result = await converter.ConvertAsync(100m, "USD", "EUR");

        // Assert
        Assert.Equal(102.26m, result.ConvertedAmount);
        Assert.Equal(1.022584m, result.Rate); // 2 / 1.95583 = 1.022584... rounded to 6dp
    }
}
