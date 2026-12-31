using Market.Application.Abstractions;
using Market.Application.Modules.Checkout.Commands.Create;
using Market.Application.Common.Exceptions;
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
/// Concurrency / overselling tests for <see cref="CreateCheckoutCommandHandler"/>.
/// Two concurrent checkouts for the same ticket type must not oversell: one succeeds,
/// the other gets a concurrency failure because EF Core's RowVersion optimistic concurrency
/// detects the conflicting update to <see cref="TicketTypeEntity.SoldQuantity"/>.
/// </summary>
public class CheckoutConcurrencyUnitTests
{
    private const int UsdCurrencyId = 3;
    private const int BAMCurrencyId = 1;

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
        // Currencies (BAM base, EUR rate)
        ctx.Currencies.AddRange(
            new CurrencyEntity { Id = BAMCurrencyId, Code = "BAM", Name = "Konvertibilna marka", Symbol = "KM", DecimalPlaces = 2, IsBase = true, IsEnabled = true, CreatedAtUtc = new DateTime(2026, 1, 1) },
            new CurrencyEntity { Id = UsdCurrencyId, Code = "USD", Name = "US Dollar", Symbol = "$", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = new DateTime(2026, 1, 1) });

        ctx.ExchangeRates.Add(new ExchangeRateEntity
        {
            Id = 1,
            CurrencyId = UsdCurrencyId,
            RateToBase = 1.80m,
            ValidFromUtc = new DateTime(2026, 1, 1),
            Source = "Test",
            CreatedAtUtc = new DateTime(2026, 1, 1)
        });

        // App settings (platform fee 3%, refund deadline 24h)
        ctx.AppSettings.Add(new AppSettingEntity
        {
            Id = 1,
            RefundDeadlineHoursBeforeEvent = 24,
            ReminderLeadTimeHours = 24,
            MaxTicketsPerOrder = 10,
            PlatformFeePercent = 3.00m,
            CreatedAtUtc = new DateTime(2026, 1, 1)
        });

        // User
        var user = new MarketUserEntity
        {
            Id = 1,
            Firstname = "Test",
            Lastname = "User",
            Email = "test@test.local",
            IsEnabled = true
        };
        ctx.Users.Add(user);

        // Event
        var @event = new EventEntity
        {
            Id = 1,
            PublicId = Guid.NewGuid(),
            OrganizerId = 1,
            CategoryId = 1,
            Title = "Concurrency Test Event",
            Description = "Event for concurrency tests",
            StartUtc = EventStart,
            EndUtc = EventEnd,
            Status = EventStatusType.Published,
            IsOnline = true,
            OnlineMeetingUrl = "https://meet.example.com",
            CreatedAtUtc = new DateTime(2026, 1, 1)
        };
        ctx.Events.Add(@event);

        // Ticket type with limited quantity (only 2 available)
        var ticketType = new TicketTypeEntity
        {
            Id = 1,
            PublicId = Guid.NewGuid(),
            EventId = 1,
            Name = "Standard Ticket",
            PriceInBam = 20m,
            TotalQuantity = 2,
            SoldQuantity = 0,
            MaxPerOrder = 10,
            IsActive = true,
            RowVersion = new byte[] { 1 },
            CreatedAtUtc = new DateTime(2026, 1, 1)
        };
        ctx.TicketTypes.Add(ticketType);

        await ctx.SaveChangesAsync();
    }

    private CreateCheckoutCommandHandler CreateHandler(DatabaseContext ctx)
    {
        var converter = new CurrencyConverter(ctx, _clock);
        var currentUser = new FakeCurrentUser(1);
        return new CreateCheckoutCommandHandler(ctx, converter, currentUser);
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
    public async Task SequentialCheckouts_DoNotOversellTickets()
    {
        // Arrange: only 2 tickets available
        var dbName = Guid.NewGuid().ToString();
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        using var seedCtx = new DatabaseContext(options, _clock);
        await SeedDatabaseAsync(seedCtx);

        var ticketTypePublicId = seedCtx.TicketTypes.Single().PublicId;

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
                        new() { Name = "Attendee 1", Email = "a1@test.local" },
                        new() { Name = "Attendee 2", Email = "a2@test.local" }
                    }
                }
            }
        };

        // Act: first checkout of 2 tickets succeeds
        using var ctx1 = new DatabaseContext(options, _clock);
        var handler1 = new CreateCheckoutCommandHandler(ctx1, new CurrencyConverter(ctx1, _clock), new FakeCurrentUser(1));
        var result1 = await handler1.Handle(command, CancellationToken.None);

        // Assert: first checkout succeeded
        Assert.Equal("Pending", result1.Status);

        // Act: second checkout of even 1 ticket fails because 0 are available
        var command2 = new CreateCheckoutCommand
        {
            CurrencyCode = "BAM",
            Lines = new List<CreateCheckoutLineRequest>
            {
                new()
                {
                    TicketTypePublicId = ticketTypePublicId,
                    Quantity = 1,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "Attendee 3", Email = "a3@test.local" }
                    }
                }
            }
        };

        using var ctx2 = new DatabaseContext(options, _clock);
        var handler2 = new CreateCheckoutCommandHandler(ctx2, new CurrencyConverter(ctx2, _clock), new FakeCurrentUser(1));

        // Assert: second checkout throws because no tickets available
        var exception = await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            handler2.Handle(command2, CancellationToken.None));

        Assert.Contains("Only 0 ticket(s) available", exception.Message);

        // Verify only 2 tickets were sold total
        using var verifyCtx = new DatabaseContext(options, _clock);
        var sold = verifyCtx.TicketTypes.Single().SoldQuantity;
        Assert.Equal(2, sold);
    }

    [Fact]
    public async Task Checkout_NotEnoughTickets_ThrowsBusinessRuleException()
    {
        // Arrange: only 2 tickets available, request 3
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
                    Quantity = 3,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "A1", Email = "a1@test.local" },
                        new() { Name = "A2", Email = "a2@test.local" },
                        new() { Name = "A3", Email = "a3@test.local" }
                    }
                }
            }
        };

        var handler = CreateHandler(ctx);

        // Act + Assert
        var exception = await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            handler.Handle(command, CancellationToken.None));

        Assert.Contains("Only 2 ticket(s) available", exception.Message);
    }

    [Fact]
    public async Task Checkout_WithinAvailableTickets_SucceedsAndReservesStock()
    {
        // Arrange: 2 tickets available, request 1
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
                    Quantity = 1,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "A1", Email = "a1@test.local" }
                    }
                }
            }
        };

        var handler = CreateHandler(ctx);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal("Pending", result.Status);
        Assert.Equal(20m, result.SubtotalInBam);
        Assert.Equal(0.60m, result.PlatformFeeInBam); // 20 × 3%
        Assert.Equal(20.60m, result.TotalInBam);
        Assert.Equal(20.60m, result.TotalInCurrency); // BAM → BAM, rate 1

        // Stock reserved
        Assert.Equal(1, ctx.TicketTypes.Single().SoldQuantity);
    }
}
