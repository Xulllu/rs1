namespace Market.Application.Modules.Events.Favorites.Queries.Get;

public sealed class GetMyFavoritesQueryDto
{
    public required Guid PublicId { get; init; }
    public required string Title { get; init; }
    public required string Slug { get; init; }
    public string? BannerImageUrl { get; init; }
    public required DateTime StartUtc { get; init; }
    public required DateTime EndUtc { get; init; }
    public required string CityName { get; init; }
    public required string VenueName { get; init; }
    public decimal? MinTicketPriceInBam { get; init; }
}