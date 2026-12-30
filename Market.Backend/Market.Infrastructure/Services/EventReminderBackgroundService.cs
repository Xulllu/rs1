using Market.Application.Abstractions;
using Market.Domain.Entities.System;
using Market.Domain.Entities.Ticketing;
using Market.Domain.Enums;
using Market.Infrastructure.Email;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Market.Infrastructure.Services;

/// <summary>
/// Runs every hour and sends event-reminder notifications once per paid order,
/// using <see cref="AppSettingEntity.ReminderLeadTimeHours"/> as the lead time.
/// Logs every run to <see cref="BackgroundJobLogEntity"/>.
/// </summary>
public sealed class EventReminderBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EventReminderBackgroundService> _logger;
    private readonly IEmailSender _emailSender;

    public EventReminderBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<EventReminderBackgroundService> logger,
        IEmailSender emailSender)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _emailSender = emailSender;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("EventReminderBackgroundService started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessRemindersAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "EventReminderBackgroundService run failed.");
            }

            // Wait 1 hour before the next run, or until cancellation.
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }

        _logger.LogInformation("EventReminderBackgroundService stopped.");
    }

    private async Task ProcessRemindersAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<IAppDbContext>();

        // Read the reminder lead time from AppSettings (Id = 1).
        var settings = await ctx.AppSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(ct);

        if (settings is null)
        {
            _logger.LogWarning("AppSettings not found; skipping reminder run.");
            return;
        }

        int leadTimeHours = settings.ReminderLeadTimeHours;
        var nowUtc = DateTime.UtcNow;
        var reminderWindowStart = nowUtc.AddHours(-1); // last hour, so we don't miss orders between runs
        var reminderWindowEnd = nowUtc.AddHours(leadTimeHours);

        // Paid orders that haven't been reminded yet, whose event starts within the lead time window.
        var orders = await ctx.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .ThenInclude(oi => oi.TicketType)
            .ThenInclude(tt => tt.Event)
            .Where(o => o.Status == OrderStatusType.Paid
                 && o.ReminderSentAtUtc == null
                 && o.Items.Any(i => i.TicketType.Event.StartUtc >= reminderWindowStart
                                  && i.TicketType.Event.StartUtc <= reminderWindowEnd))
            .ToListAsync(ct);

        int processed = 0;

        foreach (var order in orders)
        {
            var user = order.User;
            if (user is null) continue;

            var eventTitles = order.Items
                .Select(i => i.TicketType?.Event?.Title ?? "Event")
                .Distinct()
                .ToList();

            var notification = new NotificationEntity
            {
                UserId = user.Id,
                Type = NotificationType.EventReminder,
                Title = $"Reminder: {string.Join(", ", eventTitles)}",
                Message = $"Your event(s) start within {leadTimeHours} hours. Don't forget your tickets!",
                RelatedEventId = order.Items.FirstOrDefault()?.TicketType?.EventId,
                IsRead = false
            };

            ctx.Notifications.Add(notification);

            order.ReminderSentAtUtc = nowUtc;

            // Send an in-app notification email (dev: written to log).
            await _emailSender.SendAsync(
                user.Email,
                notification.Title,
                $"<p>{notification.Message}</p><p>Order: {order.OrderNumber}</p>",
                ct);

            processed++;
        }

        await ctx.SaveChangesAsync(ct);

        // Log the run.
        var log = new BackgroundJobLogEntity
        {
            JobName = "EventReminder",
            StartedAtUtc = nowUtc,
            FinishedAtUtc = DateTime.UtcNow,
            IsSuccess = true,
            ProcessedCount = processed,
            Details = $"Sent {processed} event reminder(s) with {leadTimeHours}h lead time."
        };

        ctx.BackgroundJobLogs.Add(log);
        await ctx.SaveChangesAsync(ct);

        _logger.LogInformation("EventReminder run completed: {ProcessedCount} reminders sent.", processed);
    }
}