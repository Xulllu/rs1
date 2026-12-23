namespace Market.Application.Modules.Geography.Cities.Queries.Lookup;

public sealed class LookupCitiesQuery : IRequest<List<LookupCitiesQueryDto>>
{
    public string? Search { get; init; }
    public string? CountryCode { get; init; }
    public bool OnlyEnabled { get; init; } = true;
    public int Limit { get; init; } = 10;
}