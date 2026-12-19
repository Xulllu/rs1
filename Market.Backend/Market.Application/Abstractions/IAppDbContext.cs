using Market.Domain.Entities.Events;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Geography;
using Market.Domain.Entities.System;
using Market.Domain.Entities.Ticketing;

namespace Market.Application.Abstractions;

// Application layer -> Adding new DBset properties so Application handlers can query all QuickTick tables.
public interface IAppDbContext
{
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }

    DbSet<CurrencyEntity> Currencies { get; }
    DbSet<ExchangeRateEntity> ExchangeRates { get; }

    DbSet<CityEntity> Cities { get; }
    DbSet<VenueEntity> Venues { get; }

    DbSet<EventCategoryEntity> EventCategories { get; }
    DbSet<TagEntity> Tags { get; }
    DbSet<EventEntity> Events { get; }
    DbSet<TicketTypeEntity> TicketTypes { get; }
    DbSet<EventTagEntity> EventTags { get; }
    DbSet<EventFavoriteEntity> EventFavorites { get; }
    DbSet<EventReviewEntity> EventReviews { get; }

    DbSet<OrderEntity> Orders { get; }
    DbSet<OrderItemEntity> OrderItems { get; }
    DbSet<TicketEntity> Tickets { get; }
    DbSet<PaymentTransactionEntity> PaymentTransactions { get; }
    DbSet<RefundEntity> Refunds { get; }

    DbSet<AppSettingEntity> AppSettings { get; }
    DbSet<NotificationEntity> Notifications { get; }
    DbSet<BackgroundJobLogEntity> BackgroundJobLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}