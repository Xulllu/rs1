using Market.Domain.Enums;

namespace Market.Application.Modules.Events.Events.Queries.List;

public sealed class ListEventsQuery : BasePagedQuery<ListEventsQueryDto>
{
    public string? Search { get; init; }
    public int? CategoryId { get; init; }
    public int? CityId { get; init; }
    public Guid? VenuePublicId { get; init; }
    public int? TagId { get; init; }
    public bool? IsOnline { get; init; }
    public bool? IsFeatured { get; init; }
    public DateTime? FromUtc { get; init; }
    public DateTime? ToUtc { get; init; }
    public EventStatusType? Status { get; init; }
    public bool OnlyMine { get; init; }
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
    public decimal? MinPriceInBam { get; init; }
    public decimal? MaxPriceInBam { get; init; }
    public bool? HasAvailableTickets { get; init; }
}