using Market.Application.Abstractions;
using Market.Application.Modules.Checkout.Commands.Create;
using Market.Application.Modules.Checkout.Queries.Calculate;
using Market.Domain.Entities.Events;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.System;
using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;
using Market.Infrastructure.Common;
using Market.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.CheckoutTests.UnitTests;

/// <summary>
/// Fee calculation tests for <see cref="CreateCheckoutCommandHandler"/> and
/// <see cref="CalculateCheckoutQueryHandler"/>: platform fee percentage applied to subtotal,
/// total = subtotal + fee, currency conversion.
/// </summary>
public class FeeCalculationUnitTests
{
    private const int BAMCurrencyId = 1;
    private const int EURCurrencyId = 2;

    private static readonly DateTime EventStart = new(2026, 6, 15, 18, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime EventEnd = new(2026, 6, 15, 20, 0, 0, DateTimeKind.Utc);

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero));

    private DatabaseContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new DatabaseContext(options, _clock);
    }

    private async Task SeedDatabaseAsync(DatabaseContext ctx)
    {
        ctx.Currencies.AddRange(
            new CurrencyEntity { Id = BAMCurrencyId, Code = "BAM", Name = "Konvertibilna marka", Symbol = "KM", DecimalPlaces = 2, IsBase = true, IsEnabled = true, CreatedAtUtc = new DateTime(2026, 1, 1) },
            new CurrencyEntity { Id = EURCurrencyId, Code = "EUR", Name = "Euro", Symbol = "€", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = new DateTime(2026, 1, 1) });

        ctx.ExchangeRates.Add(new ExchangeRateEntity
        {
            Id = 1,
            CurrencyId = EURCurrencyId,
            RateToBase = 1.95583m,
            ValidFromUtc = new DateTime(1999, 1, 1),
            Source = "CBBiH",
            CreatedAtUtc = new DateTime(2026, 1, 1)
        });

        ctx.AppSettings.Add(new AppSettingEntity
        {
            Id = 1,
            RefundDeadlineHoursBeforeEvent = 24,
            ReminderLeadTimeHours = 24,
            MaxTicketsPerOrder = 10,
            PlatformFeePercent = 3.00m,
            CreatedAtUtc = new DateTime(2026, 1, 1)
        });

        var user = new MarketUserEntity { Id = 1, Firstname = "Test", Lastname = "User", Email = "test@test.local", IsEnabled = true };
        ctx.Users.Add(user);

        var @event = new EventEntity
        {
            Id = 1,
            PublicId = Guid.NewGuid(),
            OrganizerId = 1,
            CategoryId = 1,
            Title = "Fee Test Event",
            Description = "Event for fee tests",
            StartUtc = EventStart,
            EndUtc = EventEnd,
            Status = EventStatusType.Published,
            IsOnline = true,
            OnlineMeetingUrl = "https://meet.example.com",
            CreatedAtUtc = new DateTime(2026, 1, 1)
        };
        ctx.Events.Add(@event);

        var ticketType = new TicketTypeEntity
        {
            Id = 1,
            PublicId = Guid.NewGuid(),
            EventId = 1,
            Name = "Standard Ticket",
            PriceInBam = 20m,
            TotalQuantity = 10,
            SoldQuantity = 0,
            MaxPerOrder = 10,
            IsActive = true,
            RowVersion = new byte[] { 1 },
            CreatedAtUtc = new DateTime(2026, 1, 1)
        };
        ctx.TicketTypes.Add(ticketType);

        await ctx.SaveChangesAsync();
    }

    private CreateCheckoutCommandHandler CreateCheckoutHandler(DatabaseContext ctx)
    {
        var converter = new CurrencyConverter(ctx, _clock);
        var currentUser = new FakeCurrentUser(1);
        return new CreateCheckoutCommandHandler(ctx, converter, currentUser);
    }

    private CalculateCheckoutQueryHandler CreateCalculateHandler(DatabaseContext ctx)
    {
        var converter = new CurrencyConverter(ctx, _clock);
        var currentUser = new FakeCurrentUser(1);
        return new CalculateCheckoutQueryHandler(ctx, converter, currentUser);
    }

    private sealed class FakeCurrentUser(int userId) : IAppCurrentUser
    {
        public int? UserId => userId;
        public string? Email => null;
        public bool IsAuthenticated => true;
        public bool IsAdmin => false;
        public bool IsManager => false;
        public bool IsEmployee => false;
    }

    [Fact]
    public async Task CreateCheckout_PlatformFee_ThreePercentOfSubtotal()
    {
        // Arrange: 2 tickets × 20 BAM = 40 BAM subtotal, fee = 3% × 40 = 1.20 BAM
        using var ctx = GetInMemoryDbContext();
        await SeedDatabaseAsync(ctx);

        var ticketTypePublicId = ctx.TicketTypes.Single().PublicId;

        var command = new CreateCheckoutCommand
        {
            CurrencyCode = "BAM",
            Lines = new List<CreateCheckoutLineRequest>
            {
                new()
                {
                    TicketTypePublicId = ticketTypePublicId,
                    Quantity = 2,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "A1", Email = "a1@test.local" },
                        new() { Name = "A2", Email = "a2@test.local" }
                    }
                }
            }
        };

        var handler = CreateCheckoutHandler(ctx);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(40m, result.SubtotalInBam);
        Assert.Equal(1.20m, result.PlatformFeeInBam); // 40 × 3%
        Assert.Equal(41.20m, result.TotalInBam);
        Assert.Equal(41.20m, result.TotalInCurrency); // BAM → BAM
    }

    [Fact]
    public async Task CalculateCheckout_PlatformFee_ThreePercentOfSubtotal()
    {
        // Arrange: 3 tickets × 20 BAM = 60 BAM subtotal, fee = 3% × 60 = 1.80 BAM
        using var ctx = GetInMemoryDbContext();
        await SeedDatabaseAsync(ctx);

        var ticketTypePublicId = ctx.TicketTypes.Single().PublicId;

        var query = new CalculateCheckoutQuery
        {
            Lines = new List<CheckoutLineRequest>
            {
                new() { TicketTypePublicId = ticketTypePublicId, Quantity = 3 }
            },
            CurrencyCode = "BAM"
        };

        var handler = CreateCalculateHandler(ctx);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Equal(60m, result.SubtotalInBam);
        Assert.Equal(1.80m, result.PlatformFeeInBam); // 60 × 3%
        Assert.Equal(61.80m, result.TotalInBam);
        Assert.Equal(3.00m, result.PlatformFeePercent);
    }

    [Fact]
    public async Task CreateCheckout_ConvertedToEur_AppliesExchangeRate()
    {
        // Arrange: 1 ticket × 20 BAM = 20 BAM subtotal, fee = 0.60 BAM, total = 20.60 BAM
        // 20.60 / 1.95583 = 10.53 EUR (rounded to 2 decimal places)
        using var ctx = GetInMemoryDbContext();
        await SeedDatabaseAsync(ctx);

        var ticketTypePublicId = ctx.TicketTypes.Single().PublicId;

        var command = new CreateCheckoutCommand
        {
            CurrencyCode = "EUR",
            Lines = new List<CreateCheckoutLineRequest>
            {
                new()
                {
                    TicketTypePublicId = ticketTypePublicId,
                    Quantity = 1,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "A1", Email = "a1@test.local" }
                    }
                }
            }
        };

        var handler = CreateCheckoutHandler(ctx);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(20m, result.SubtotalInBam);
        Assert.Equal(0.60m, result.PlatformFeeInBam);
        Assert.Equal(20.60m, result.TotalInBam);
        Assert.Equal("EUR", result.CurrencyCode);
        Assert.True(result.AppliedExchangeRate > 0);
        Assert.True(result.TotalInCurrency > 0);
        // 20.60 / 1.95583 ≈ 10.5327... → 10.53 EUR
        Assert.Equal(10.53m, result.TotalInCurrency);
    }

    [Fact]
    public async Task CalculateCheckout_ConvertedToEur_AppliesExchangeRate()
    {
        // Arrange: 1 ticket × 20 BAM = 20 BAM subtotal, fee = 0.60 BAM, total = 20.60 BAM
        using var ctx = GetInMemoryDbContext();
        await SeedDatabaseAsync(ctx);

        var ticketTypePublicId = ctx.TicketTypes.Single().PublicId;

        var query = new CalculateCheckoutQuery
        {
            Lines = new List<CheckoutLineRequest>
            {
                new() { TicketTypePublicId = ticketTypePublicId, Quantity = 1 }
            },
            CurrencyCode = "EUR"
        };

        var handler = CreateCalculateHandler(ctx);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Equal(20m, result.SubtotalInBam);
        Assert.Equal(0.60m, result.PlatformFeeInBam);
        Assert.Equal(20.60m, result.TotalInBam);
        Assert.Equal("EUR", result.CurrencyCode);
        Assert.Equal(10.53m, result.TotalInCurrency);
    }
}
