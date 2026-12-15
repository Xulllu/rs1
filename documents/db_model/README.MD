# QuickTick – Database & Class Diagram Documentation

![QuickTick Class Diagram](./class-diagram.png)

> **Overview:** QuickTick is an event discovery and ticketing platform built with Clean Architecture, CQRS, and Entity Framework Core. Internal primary/foreign keys (`Id`) stay inside the database, while API-exposed entities use a unique `PublicId` to prevent IDOR and database enumeration.

---

## 1. Base Class

### `BaseEntity` *(Abstract)*
Shared base class inherited by all main entities (`AppUser`, `RefreshToken`, `PasswordResetToken`, `City`, `Venue`, `EventCategory`, `Event`, `TicketType`, `Tag`, `EventReview`, `Currency`, `ExchangeRate`, `Order`, `OrderItem`, `Ticket`, `PaymentTransaction`, `Refund`, `Notification`, `BackgroundJobLog`).
- **What it does:** Provides `Id` (PK), `IsDeleted` (soft-delete flag for global EF Core query filters), `CreatedAtUtc`, and `ModifiedAtUtc`.
- **Not inherited by:** Pure many-to-many join tables (`EventTag`, `EventFavorite`) and the single-row configuration table (`AppSetting`).

---

## 2. Identity Zone

### `AppUser`
Represents every account in QuickTick (both regular users who buy/organize events and system administrators).
- **Key fields:** `PublicId`, `FirstName`, `LastName`, `Email`, `PasswordHash`, `IsAdmin`, `IsEnabled`, `CityId` (nullable), `Address`, `AcceptedTermsAtUtc`, `TermsVersion`, `TokenVersion`.
- **Connections:**
  - Optionally belongs to a `City` (`CityId`).
  - Has many `RefreshToken`s and `PasswordResetToken`s.
  - Organizes `Event`s, favorites events (`EventFavorite`), writes `EventReview`s, places `Order`s, owns `Ticket`s, makes `PaymentTransaction`s, and receives `Notification`s.
  - Admins can update `AppSetting` (`UpdatedByUserId`).

### `RefreshToken`
Stores hashed refresh tokens for secure session rotation and revocation.
- **Connections:** Many-to-one with `AppUser` (`UserId`).

### `PasswordResetToken`
Stores hashed one-time tokens with expiration for password recovery.
- **Connections:** Many-to-one with `AppUser` (`UserId`).

---

## 3. Geography & Catalog Zone

### `City`
Standardized city lookup used for venue addresses, user profiles, and event search filters.
- **Connections:** One-to-many with `Venue` (`Venue.CityId`) and `AppUser` (`AppUser.CityId`).

### `Venue`
Reusable physical event locations with map coordinates for Leaflet/Google Maps integration.
- **Key fields:** `PublicId`, `Name`, `Address`, `CityId`, `Latitude`, `Longitude`, `Capacity`, `Description`.
- **Connections:** Belongs to `City` (`CityId`); hosts many `Event`s (`Event.VenueId`).

### `EventCategory`
High-level event categories (e.g., Concerts, Sports, Tech) with SEO-friendly `Slug`s and Material icons.
- **Connections:** One-to-many with `Event` (`Event.CategoryId`).

### `Tag`
Flexible search/filter labels (e.g., `#rock`, `#outdoor`, `#free`).
- **Connections:** Connected to `Event` via `EventTag`.

---

## 4. Core Event Zone

### `Event`
The central entity representing a physical or online event.
- **Key fields:** `PublicId`, `Title`, `Slug`, `Description`, `OrganizerId`, `CategoryId`, `VenueId` (nullable), `IsOnline`, `OnlineMeetingUrl`, `StartDateUtc`, `EndDateUtc`, `ImageUrl`, `Status`, `AverageRating`, `ReviewCount`.
- **Connections:**
  - Organized by an `AppUser` (`OrganizerId`), categorized by `EventCategory` (`CategoryId`), and optionally hosted at a `Venue` (`VenueId`).
  - Has one or more `TicketType`s, plus `EventTag`s, `EventFavorite`s, `EventReview`s, and issued `Ticket`s.

### `TicketType`
Pricing tiers for an event (e.g., Early Bird, VIP, General Admission).
- **Key fields:** `PublicId`, `EventId`, `Name`, `PriceInBam`, `QuantityTotal`, `QuantitySold`, `SalesStartUtc`, `SalesEndUtc`, `RowVersion`.
- **Overselling protection:** `RowVersion` (`byte[]`) enables SQL Server optimistic concurrency so two buyers cannot purchase the last ticket simultaneously.
- **Connections:** Belongs to `Event` (`EventId`); referenced by `OrderItem` and `Ticket`.

### `EventTag` *(Join Table)*
Composite primary key `(EventId, TagId)` linking `Event` and `Tag`.

### `EventFavorite` *(Join Table)*
Composite primary key `(UserId, EventId)` storing user bookmarks for events.

### `EventReview`
Ratings (1–5) and comments left by users after an event ends.
- **Connections:** Links `Event` (`EventId`) and `AppUser` (`UserId`).

---

## 5. Finance, Orders & Tickets Zone

### `Currency` & `ExchangeRate`
Multi-currency support with `BAM` as the base currency and full historical exchange rates (`RateToBase`, `ValidFromUtc`, `Source`).
- **Connections:** `Currency` has many `ExchangeRate`s and is referenced by `Order`, `PaymentTransaction`, and `Refund`.

### `Order`
Represents a checkout purchase, storing both base (`BAM`) and chosen payment currency totals.
- **Key fields:** `PublicId`, `OrderNumber`, `UserId`, `Status`, `CurrencyId`, `AppliedExchangeRate`, `PlatformFeePercentSnapshot`, `SubtotalInBam`, `PlatformFeeInBam`, `TotalInBam`, `TotalInCurrency`, `AcceptedTermsAtUtc`, `ReminderSentAtUtc`.
- **Connections:** Placed by `AppUser` (`UserId`), billed in `Currency` (`CurrencyId`), contains `OrderItem`s, and links to `PaymentTransaction`s and `Refund`s.

### `OrderItem`
Line items inside an `Order` (e.g., `2x VIP Ticket`).
- **Connections:** Belongs to `Order` (`OrderId`) and references `TicketType` (`TicketTypeId`); generates individual `Ticket`s.

### `Ticket`
Individual digital pass generated per purchased seat/quantity, each with its own `TicketCode`, `QrCodePayload`, and `CheckedInAtUtc`.
- **Connections:** Generated by `OrderItem` (`OrderItemId`), linked to `Event` (`EventId`), `TicketType` (`TicketTypeId`), and `AppUser` (`OwnerUserId`).

### `PaymentTransaction`
Records every Stripe payment attempt, freezing the exact `CurrencyId` and `AppliedExchangeRate` used at payment time.
- **Connections:** Links to `Order` (`OrderId`), `AppUser` (`UserId`), `Currency` (`CurrencyId`), and any resulting `Refund`s.

### `Refund`
Separate financial ledger table for order cancellations/refunds, storing the refund-time `AppliedExchangeRate`, amounts, `StripeRefundId`, and `Reason`.
- **Connections:** Links to `Order` (`OrderId`), `PaymentTransaction` (`PaymentTransactionId`), and `Currency` (`CurrencyId`).

---

## 6. Notifications, Settings & Jobs Zone

### `Notification`
In-app notification center entries with read/unread tracking (`IsRead`, `ReadAtUtc`) and `RelatedEntityPublicId` for deep-linking.
- **Connections:** Belongs to `AppUser` (`UserId`).

### `AppSetting` *(Single-Row Config)*
Admin-managed platform settings:
- `RefundDeadlineHoursBeforeEvent` (e.g., `24`)
- `ReminderLeadTimeHours` (e.g., `24`)
- `MaxTicketsPerOrder` (e.g., `10`)
- `PlatformFeePercent` (e.g., `3.00%`)
- **Connections:** Tracks the admin who last updated it (`UpdatedByUserId` → `AppUser`).

### `BackgroundJobLog`
Audit log of scheduled background worker runs (e.g., 24h event reminder emails), tracking `StartedAtUtc`, `FinishedAtUtc`, `Status`, `ItemsProcessed`, and `ErrorMessage`.
