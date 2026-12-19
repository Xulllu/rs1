// MarketUserEntity.cs
using Market.Domain.Common;
using Market.Domain.Entities.Events;
using Market.Domain.Entities.System;
using Market.Domain.Entities.Ticketing;

namespace Market.Domain.Entities.Identity;

public sealed class MarketUserEntity : BaseEntity
{
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Street and house number, e.g. "Maršala Tita 1". (optional)
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// City, e.g. "Sarajevo". (optional)
    /// </summary>
    public string? City { get; set; }

    public bool IsAdmin { get; set; }
    public bool IsManager { get; set; }
    public bool IsEmployee { get; set; }
    public int TokenVersion { get; set; } = 0;// For global revocation
    public bool IsEnabled { get; set; } = true; // New accounts are enabled unless explicitly disabled

    /// <summary>
    /// Navigation collections from new entites.
    /// </summary>
    public ICollection<RefreshTokenEntity> RefreshTokens { get; private set; } = new List<RefreshTokenEntity>();

    public ICollection<EventEntity> OrganizedEvents { get; private set; } = new List<EventEntity>();
    public ICollection<OrderEntity> Orders { get; private set; } = new List<OrderEntity>();
    public ICollection<TicketEntity> Tickets { get; private set; } = new List<TicketEntity>();
    public ICollection<EventFavoriteEntity> FavoriteEvents { get; private set; } = new List<EventFavoriteEntity>();
    public ICollection<EventReviewEntity> Reviews { get; private set; } = new List<EventReviewEntity>();
    public ICollection<NotificationEntity> Notifications { get; private set; } = new List<NotificationEntity>();

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int FirstnameMaxLength = 100;

        public const int LastnameMaxLength = 100;

        public const int EmailMaxLength = 200;

        public const int AddressMaxLength = 200;

        public const int CityMaxLength = 100;
    }
}