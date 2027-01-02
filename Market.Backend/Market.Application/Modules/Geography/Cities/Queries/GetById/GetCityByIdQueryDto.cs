namespace Market.Application.Modules.Geography.Cities.Queries.GetById;

public sealed class GetCityByIdQueryDto
{
    public required int Id { get; init; }
    public required Guid PublicId { get; init; }
    public required string Name { get; init; }
    public required string CountryCode { get; init; }
    public required bool IsEnabled { get; init; }
}