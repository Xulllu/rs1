namespace Market.Application.Modules.Geography.Venues.Commands.Delete;

public sealed class DeleteVenueCommand : IRequest<Unit>
{
    public required Guid PublicId { get; init; }
}