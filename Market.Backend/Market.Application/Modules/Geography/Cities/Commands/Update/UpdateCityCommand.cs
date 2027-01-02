namespace Market.Application.Modules.Geography.Cities.Commands.Update;

public sealed class UpdateCityCommand : IRequest<Unit>
{
    [JsonIgnore]
    public Guid PublicId { get; set; }

    public required string Name { get; init; }
    public string CountryCode { get; init; } = "BA";
    public bool IsEnabled { get; init; } = true;
}