using Market.Domain.Enums;

namespace Market.Application.Modules.Events.Events.Queries.List;

public sealed class ListEventsQueryDto
{
    public required Guid PublicId { get; init; }
    public required string Title { get; init; }
    public required string Slug { get; init; }
    public string? BannerImageUrl { get; init; }
    public required DateTime StartUtc { get; init; }
    public required DateTime EndUtc { get; init; }
    public required bool IsOnline { get; init; }
    public required EventStatusType Status { get; init; }
    public required bool IsFeatured { get; init; }
    public required decimal AverageRating { get; init; }
    public required int ReviewCount { get; init; }

    public required int CategoryId { get; init; }
    public required string CategoryName { get; init; }

    public Guid? VenuePublicId { get; init; }
    public string? VenueName { get; init; }
    public string? CityName { get; init; }

    public decimal? MinTicketPriceInBam { get; init; }
    public required List<string> Tags { get; init; }
}