using Market.Application.Abstractions;
using Market.Domain.Entities.Events;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Geography;
using Market.Domain.Entities.System;
using Market.Domain.Entities.Ticketing;

namespace Market.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    //Adding exact same "using statements" and "DBset properties"(using=>set<...>())
    public DbSet<MarketUserEntity> Users => Set<MarketUserEntity>();

    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<PasswordResetTokenEntity> PasswordResetTokens => Set<PasswordResetTokenEntity>();

    public DbSet<CurrencyEntity> Currencies => Set<CurrencyEntity>();
    public DbSet<ExchangeRateEntity> ExchangeRates => Set<ExchangeRateEntity>();

    public DbSet<CityEntity> Cities => Set<CityEntity>();
    public DbSet<VenueEntity> Venues => Set<VenueEntity>();

    public DbSet<EventCategoryEntity> EventCategories => Set<EventCategoryEntity>();
    public DbSet<TagEntity> Tags => Set<TagEntity>();
    public DbSet<EventEntity> Events => Set<EventEntity>();
    public DbSet<TicketTypeEntity> TicketTypes => Set<TicketTypeEntity>();
    public DbSet<EventTagEntity> EventTags => Set<EventTagEntity>();
    public DbSet<EventFavoriteEntity> EventFavorites => Set<EventFavoriteEntity>();
    public DbSet<EventReviewEntity> EventReviews => Set<EventReviewEntity>();

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();
    public DbSet<TicketEntity> Tickets => Set<TicketEntity>();
    public DbSet<PaymentTransactionEntity> PaymentTransactions => Set<PaymentTransactionEntity>();
    public DbSet<RefundEntity> Refunds => Set<RefundEntity>();

    public DbSet<AppSettingEntity> AppSettings => Set<AppSettingEntity>();
    public DbSet<NotificationEntity> Notifications => Set<NotificationEntity>();
    public DbSet<BackgroundJobLogEntity> BackgroundJobLogs => Set<BackgroundJobLogEntity>();

    private readonly TimeProvider _clock;

    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}