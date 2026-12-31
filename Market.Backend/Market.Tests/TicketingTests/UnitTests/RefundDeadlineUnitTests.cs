using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Ticketing.Orders.Commands.Refund;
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

namespace Market.Tests.TicketingTests.UnitTests;

/// <summary>
/// Refund deadline tests for <see cref="RefundOrderHandler"/>.
/// Orders can only be refunded if the event starts more than
/// <see cref="AppSettingEntity.RefundDeadlineHoursBeforeEvent"/> hours away.
/// </summary>
public class RefundDeadlineUnitTests
{
    private static readonly DateTime RefundDeadlineEventStart = DateTime.UtcNow.AddHours(48); // 48h from now, more than 24h deadline
    private static readonly DateTime TooSoonEventStart = DateTime.UtcNow.AddHours(1); // 1h from now, within 24h deadline

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 6, 14, 18, 0, 0, TimeSpan.Zero));

    private DatabaseContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new DatabaseContext(options, _clock);
    }

    private async Task SeedDatabaseAsync(DatabaseContext ctx, DateTime eventStartUtc)
    {
        // Currencies
        ctx.Currencies.AddRange(
            new CurrencyEntity { Id = 1, Code = "BAM", Name = "Konvertibilna marka", Symbol = "KM", DecimalPlaces = 2, IsBase = true, IsEnabled = true, CreatedAtUtc = new DateTime(2026, 1, 1) },
            new CurrencyEntity { Id = 2, Code = "EUR", Name = "Euro", Symbol = "€", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = new DateTime(2026, 1, 1) });

        // App settings: refund deadline 24 hours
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
        var user = new MarketUserEntity { Id = 1, Firstname = "Test", Lastname = "User", Email = "test@test.local", IsEnabled = true };
        ctx.Users.Add(user);

        // Event
        var @event = new EventEntity
        {
            Id = 1,
            PublicId = Guid.NewGuid(),
            OrganizerId = 1,
            CategoryId = 1,
            Title = "Refund Test Event",
            Description = "Event for refund deadline tests",
            StartUtc = eventStartUtc,
            EndUtc = eventStartUtc.AddHours(2),
            Status = EventStatusType.Published,
            IsOnline = true,
            OnlineMeetingUrl = "https://meet.example.com",
            CreatedAtUtc = new DateTime(2026, 1, 1)
        };
        ctx.Events.Add(@event);

        // Ticket type
        var ticketType = new TicketTypeEntity
        {
            Id = 1,
            PublicId = Guid.NewGuid(),
            EventId = 1,
            Name = "Standard Ticket",
            PriceInBam = 20m,
            TotalQuantity = 10,
            SoldQuantity = 1,
            MaxPerOrder = 10,
            IsActive = true,
            RowVersion = new byte[] { 1 },
            CreatedAtUtc = new DateTime(2026, 1, 1)
        };
        ctx.TicketTypes.Add(ticketType);

        // Order (Paid)
        var order = new OrderEntity
        {
            Id = 1,
            PublicId = Guid.NewGuid(),
            UserId = 1,
            CurrencyId = 1,
            AppliedExchangeRate = 1m,
            SubtotalInBam = 20m,
            PlatformFeeInBam = 0.60m,
            TotalInBam = 20.60m,
            TotalInCurrency = 20.60m,
            Status = OrderStatusType.Paid,
            PaidAtUtc = _clock.GetUtcNow().UtcDateTime,
            CreatedAtUtc = new DateTime(2026, 1, 1)
        };
        ctx.Orders.Add(order);

        // Order item
        var orderItem = new OrderItemEntity
        {
            Id = 1,
            OrderId = 1,
            TicketTypeId = 1,
            Quantity = 1,
            UnitPriceInBam = 20m,
            LineTotalInBam = 20m,
            Order = order,
            TicketType = ticketType
        };
        ctx.OrderItems.Add(orderItem);

        // Ticket
        var ticket = new TicketEntity
        {
            Id = 1,
            PublicId = Guid.NewGuid(),
            OrderItemId = 1,
            TicketTypeId = 1,
            EventId = 1,
            UserId = 1,
            TicketCode = "QT-123456-789012",
            QrPayload = "{}",
            AttendeeName = "Test User",
            AttendeeEmail = "test@test.local",
            Status = TicketStatusType.Active,
            OrderItem = orderItem,
            TicketType = ticketType,
            Event = @event,
            User = user,
            CreatedAtUtc = new DateTime(2026, 1, 1)
        };
        ctx.Tickets.Add(ticket);
        orderItem.Tickets.Add(ticket);

        // Payment (Succeeded)
        var payment = new PaymentTransactionEntity
        {
            Id = 1,
            PublicId = Guid.NewGuid(),
            OrderId = 1,
            CurrencyId = 1,
            AppliedExchangeRate = 1m,
            AmountInBam = 20.60m,
            AmountInCurrency = 20.60m,
            Provider = "Stripe",
            ExternalReference = "pi_test_123",
            Status = PaymentStatusType.Succeded,
            PaidAtUtc = _clock.GetUtcNow().UtcDateTime,
            Order = order,
            CreatedAtUtc = new DateTime(2026, 1, 1)
        };
        ctx.PaymentTransactions.Add(payment);
        order.Payments.Add(payment);

        await ctx.SaveChangesAsync();
    }

    private RefundOrderHandler CreateHandler(DatabaseContext ctx)
    {
        var stripe = new FakeStripePaymentService();
        var currentUser = new FakeCurrentUser(1);
        return new RefundOrderHandler(ctx, stripe, currentUser);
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

    private sealed class FakeStripePaymentService : IStripePaymentService
    {
        public Task<PaymentIntentResult> CreatePaymentIntentAsync(long amountInMinorUnits, string currency, IReadOnlyDictionary<string, string> metadata, CancellationToken ct = default)
            => Task.FromResult(new PaymentIntentResult("pi_test", "pi_test_secret"));

        public Task<RefundResult> RefundAsync(string paymentIntentId, long amountInMinorUnits, CancellationToken ct = default)
            => Task.FromResult(new RefundResult("re_test", "succeeded"));
    }

    [Fact]
    public async Task Refund_EventStartsInMoreThanDeadlineHours_Succeeds()
    {
        // Arrange: event starts in exactly 24h, deadline is 24h → allowed (<= deadline means blocked)
        using var ctx = GetInMemoryDbContext();
        await SeedDatabaseAsync(ctx, RefundDeadlineEventStart);

        var handler = CreateHandler(ctx);

        // Act
        var result = await handler.Handle(new RefundOrderCommand { OrderPublicId = ctx.Orders.Single().PublicId }, CancellationToken.None);

        // Assert
        Assert.Equal(Market.Domain.Enums.OrderStatusType.Refunded, ctx.Orders.Single().Status);
        Assert.Equal(TicketStatusType.Refunded, ctx.Tickets.Single().Status);
        Assert.Equal(0, ctx.TicketTypes.Single().SoldQuantity); // stock released
    }

    [Fact]
    public async Task Refund_EventStartsWithinDeadlineHours_ThrowsConflictException()
    {
        // Arrange: event starts in 1h, deadline is 24h → blocked
        using var ctx = GetInMemoryDbContext();
        await SeedDatabaseAsync(ctx, TooSoonEventStart);

        var handler = CreateHandler(ctx);

        // Act + Assert
        var exception = await Assert.ThrowsAsync<MarketConflictException>(() =>
            handler.Handle(new RefundOrderCommand { OrderPublicId = ctx.Orders.Single().PublicId }, CancellationToken.None));

        Assert.Contains("refund deadline", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Refund_AlreadyRefundedOrder_ThrowsBusinessRuleException()
    {
        // Arrange: order already refunded
        using var ctx = GetInMemoryDbContext();
        await SeedDatabaseAsync(ctx, RefundDeadlineEventStart);

        var order = ctx.Orders.Single();
        order.Status = OrderStatusType.Refunded;
        await ctx.SaveChangesAsync();

        var handler = CreateHandler(ctx);

        // Act + Assert
        var exception = await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            handler.Handle(new RefundOrderCommand { OrderPublicId = order.PublicId }, CancellationToken.None));

        Assert.Contains("already Refunded", exception.Message);
    }

    [Fact]
    public async Task Refund_NotPaidOrder_ThrowsBusinessRuleException()
    {
        // Arrange: order is Pending, not Paid
        using var ctx = GetInMemoryDbContext();
        await SeedDatabaseAsync(ctx, RefundDeadlineEventStart);

        var order = ctx.Orders.Single();
        order.Status = OrderStatusType.Pending;
        await ctx.SaveChangesAsync();

        var handler = CreateHandler(ctx);

        // Act + Assert
        var exception = await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            handler.Handle(new RefundOrderCommand { OrderPublicId = order.PublicId }, CancellationToken.None));

        Assert.Contains("is not paid", exception.Message);
    }
}
