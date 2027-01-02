namespace Market.Application.Modules.Geography.Cities.Commands.Delete;

public sealed class DeleteCityCommand : IRequest<Unit>
{
    public required Guid PublicId { get; init; }
}