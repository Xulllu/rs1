namespace Market.Application.Modules.Geography.Cities.Queries.List;

public sealed class ListCitiesQueryDto
{
    public required Guid PublicId { get; init; }
    public required string Name { get; init; }
    public required string CountryCode { get; init; }
    public required bool IsEnabled { get; init; }
}