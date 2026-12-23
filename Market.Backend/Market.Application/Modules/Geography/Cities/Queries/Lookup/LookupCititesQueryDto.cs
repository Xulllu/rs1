namespace Market.Application.Modules.Geography.Cities.Queries.Lookup;

public sealed class LookupCitiesQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string CountryCode { get; init; }
}