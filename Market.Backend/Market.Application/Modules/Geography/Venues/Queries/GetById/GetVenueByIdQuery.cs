namespace Market.Application.Modules.Geography.Venues.Queries.GetById;

public sealed class GetVenueByIdQuery : IRequest<GetVenueByIdQueryDto>
{
    public required Guid PublicId { get; init; }
}