namespace Market.Application.Modules.Geography.Cities.Commands.Create;

public sealed class CreateCityCommand : IRequest<Guid>
{
    public required string Name { get; init; }
    public string CountryCode { get; init; } = "BA";
    public bool IsEnabled { get; init; } = true;
}