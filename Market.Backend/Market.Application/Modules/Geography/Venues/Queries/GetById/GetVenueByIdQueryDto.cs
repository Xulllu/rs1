namespace Market.Application.Modules.Geography.Venues.Queries.GetById;

public sealed class GetVenueByIdQueryDto
{
    public required Guid PublicId { get; init; }
    public required int CityId { get; init; }
    public required string CityName { get; init; }
    public required string CountryCode { get; init; }
    public required string Name { get; init; }
    public required string Address { get; init; }
    public required int Capacity { get; init; }
    public decimal? Latitude { get; init; }
    public decimal? Longitude { get; init; }
    public required bool IsEnabled { get; init; }
}