namespace Market.Application.Modules.Geography.Venues.Queries.List;

public sealed class ListVenuesQuery : BasePagedQuery<ListVenuesQueryDto>
{
    public string? Search { get; init; }
    public Guid? CityPublicId { get; init; }
    public string? CountryCode { get; init; }
    public int? MinCapacity { get; init; }
    public int? MaxCapacity { get; init; }
    public bool? OnlyEnabled { get; init; }
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
}