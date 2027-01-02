namespace Market.Application.Modules.Geography.Cities.Queries.GetById;

public sealed class GetCityByIdQuery : IRequest<GetCityByIdQueryDto>
{
    public required Guid PublicId { get; init; }
}