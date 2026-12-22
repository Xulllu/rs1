namespace Market.Application.Modules.Geography.Cities.Commands.Delete;

public sealed class DeleteCityCommand : IRequest<Unit>
{
    public required int Id { get; init; }
}