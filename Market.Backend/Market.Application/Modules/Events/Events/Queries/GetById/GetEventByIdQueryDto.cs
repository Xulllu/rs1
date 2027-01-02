using Market.Domain.Enums;

namespace Market.Application.Modules.Events.Events.Queries.GetById;

public sealed class GetEventByIdQueryDto
{
    public required int Id { get; init; }
    public required Guid PublicId { get; init; }
    public required string Title { get; init; }
    public required string Slug { get; init; }
    public required string Description { get; init; }
    public string? BannerImageUrl { get; init; }
    public required DateTime StartUtc { get; init; }
    public required DateTime EndUtc { get; init; }
    public required bool IsOnline { get; init; }
    public string? OnlineMeetingUrl { get; init; }
    public required EventStatusType Status { get; init; }
    public required bool IsFeatured { get; init; }
    public required decimal AverageRating { get; init; }
    public required int ReviewCount { get; init; }

    public required int OrganizerId { get; init; }
    public required string OrganizerName { get; init; }

    public required int CategoryId { get; init; }
    public required string CategoryName { get; init; }

    public Guid? VenuePublicId { get; init; }
    public string? VenueName { get; init; }
    public string? VenueAddress { get; init; }
    public string? CityName { get; init; }

    public required List<EventTagDto> Tags { get; init; }
    public required List<EventTicketTypeDto> TicketTypes { get; init; }
}

public sealed class EventTagDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
}

public sealed class EventTicketTypeDto
{
    public required Guid PublicId { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required decimal PriceInBam { get; init; }
    public required int TotalQuantity { get; init; }
    public required int SoldQuantity { get; init; }
    public required int AvailableQuantity { get; init; }
    public required int MaxPerOrder { get; init; }
    public DateTime? SaleStartUtc { get; init; }
    public DateTime? SaleEndUtc { get; init; }
    public required bool IsActive { get; init; }
}