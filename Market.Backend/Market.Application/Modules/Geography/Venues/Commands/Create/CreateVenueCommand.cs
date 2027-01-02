namespace Market.Application.Modules.Geography.Venues.Commands.Create;

public sealed class CreateVenueCommand : IRequest<Guid>
{
    public required Guid CityPublicId { get; init; }
    public required string Name { get; init; }
    public required string Address { get; init; }
    public required int Capacity { get; init; }
    public decimal? Latitude { get; init; }
    public decimal? Longitude { get; init; }
    public bool IsEnabled { get; init; } = true;
}