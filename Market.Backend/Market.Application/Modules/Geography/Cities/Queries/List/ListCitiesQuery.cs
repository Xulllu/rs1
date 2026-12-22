namespace Market.Application.Modules.Geography.Cities.Queries.List;

public sealed class ListCitiesQuery : BasePagedQuery<ListCitiesQueryDto>
{
    public string? Search { get; init; }
    public string? CountryCode { get; init; }
    public bool? OnlyEnabled { get; init; }
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
}