using Market.Application.Abstractions;
using Market.Domain.Entities.Events;
using Market.Domain.Entities.Geography;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.System;
using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;
using Market.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Market.Tests.SystemTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class EventReminderBackgroundServiceTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public EventReminderBackgroundServiceTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task EventReminder_SendsReminderOnceAndLogsRun()
    {
        using var scope = _factory.Services.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
        var cts = new CancellationTokenSource();

        // Arrange: mark any pre-existing paid orders without reminders as already reminded
        // so they don't match the reminder query (leftovers from other tests in this shared collection).
        var existingOrders = await ctx.Orders
            .Where(o => o.Status == OrderStatusType.Paid && o.ReminderSentAtUtc == null)
            .ToListAsync(cts.Token);
        foreach (var o in existingOrders)
        {
            o.ReminderSentAtUtc = DateTime.UtcNow.AddDays(-1);
        }
        await ctx.SaveChangesAsync(cts.Token);

        var settings = new AppSettingEntity { ReminderLeadTimeHours = 24 };
        ctx.AppSettings.Add(settings);
        await ctx.SaveChangesAsync(cts.Token);

        var city = new CityEntity { Name = "Test City", CountryCode = "BA", IsEnabled = true };
        ctx.Cities.Add(city);
        await ctx.SaveChangesAsync(cts.Token);

        var venue = new VenueEntity
        {
            CityId = city.Id,
            Name = "Test Venue",
            Address = "Test Address",
            Capacity = 100,
            IsEnabled = true
        };
        ctx.Venues.Add(venue);
        await ctx.SaveChangesAsync(cts.Token);

        var eventStart = DateTime.UtcNow.AddHours(12); // within 24h lead time
        var evt = new EventEntity
        {
            OrganizerId = 1,
            CategoryId = 1,
            VenueId = venue.Id,
            Title = "Test Event",
            Slug = $"test-event-{Guid.NewGuid():N}",
            Description = "Test",
            StartUtc = eventStart,
            EndUtc = eventStart.AddHours(2),
            Status = EventStatusType.Published,
            IsOnline = false
        };
        ctx.Events.Add(evt);
        await ctx.SaveChangesAsync(cts.Token);

        var ticketType = new TicketTypeEntity
        {
            EventId = evt.Id,
            Name = "Regular",
            PriceInBam = 20m,
            TotalQuantity = 100,
            SoldQuantity = 0,
            IsActive = true
        };
        ctx.TicketTypes.Add(ticketType);
        await ctx.SaveChangesAsync(cts.Token);

        var user = new MarketUserEntity
        {
            Firstname = "Reminder",
            Lastname = "User",
            Email = $"reminder-{Guid.NewGuid():N}@test.local",
            PasswordHash = "hash",
            IsEnabled = true
        };
        ctx.Users.Add(user);
        await ctx.SaveChangesAsync(cts.Token);

        var order = new OrderEntity
        {
            UserId = user.Id,
            OrderNumber = $"ORD-{Guid.NewGuid():N}[..8]",
            CurrencyId = 1,
            AppliedExchangeRate = 1m,
            SubtotalInBam = 20m,
            PlatformFeeInBam = 0.60m,
            TotalInBam = 20.60m,
            TotalInCurrency = 20.60m,
            Status = OrderStatusType.Paid,
            PaidAtUtc = DateTime.UtcNow,
            ReminderSentAtUtc = null
        };
        ctx.Orders.Add(order);
        await ctx.SaveChangesAsync(cts.Token);

        var orderItem = new OrderItemEntity
        {
            OrderId = order.Id,
            TicketTypeId = ticketType.Id,
            Quantity = 1,
            UnitPriceInBam = 20m,
            LineTotalInBam = 20m
        };
        ctx.OrderItems.Add(orderItem);
        await ctx.SaveChangesAsync(cts.Token);

        // Act: invoke the private ProcessRemindersAsync via reflection
        var service = scope.ServiceProvider.GetRequiredService<EventReminderBackgroundService>();
        var method = typeof(EventReminderBackgroundService)
            .GetMethod("ProcessRemindersAsync", BindingFlags.NonPublic | BindingFlags.Instance)!;

        await (Task)method.Invoke(service, [cts.Token])!;

        // Assert: notification was created
        var notification = await ctx.Notifications
            .FirstOrDefaultAsync(n => n.UserId == user.Id && n.Type == NotificationType.EventReminder, cts.Token);
        Assert.NotNull(notification);
        Assert.Contains("Reminder", notification.Title);

        // Assert: order.ReminderSentAtUtc was set
        var updatedOrder = await ctx.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == order.Id, cts.Token);
        Assert.NotNull(updatedOrder);
        Assert.NotNull(updatedOrder.ReminderSentAtUtc);

        // Assert: background job log was written
        var log = await ctx.BackgroundJobLogs
            .OrderByDescending(l => l.StartedAtUtc)
            .FirstOrDefaultAsync(l => l.JobName == "EventReminder", cts.Token);
        Assert.NotNull(log);
        Assert.True(log.IsSuccess);
        Assert.Equal(1, log.ProcessedCount);

        // Act again: should NOT create a duplicate reminder (ReminderSentAtUtc is set)
        await (Task)method.Invoke(service, [cts.Token])!;

        var notificationCount = await ctx.Notifications
            .CountAsync(n => n.UserId == user.Id && n.Title == notification.Title, cts.Token);
        Assert.Equal(1, notificationCount);

        // Cleanup
        ctx.Notifications.RemoveRange(ctx.Notifications.Where(n => n.UserId == user.Id));
        ctx.BackgroundJobLogs.RemoveRange(ctx.BackgroundJobLogs.Where(l => l.JobName == "EventReminder"));
        ctx.OrderItems.Remove(orderItem);
        ctx.Orders.Remove(order);
        ctx.Users.Remove(user);
        ctx.TicketTypes.Remove(ticketType);
        ctx.Events.Remove(evt);
        ctx.Venues.Remove(venue);
        ctx.Cities.Remove(city);
        await ctx.SaveChangesAsync(cts.Token);
    }
}