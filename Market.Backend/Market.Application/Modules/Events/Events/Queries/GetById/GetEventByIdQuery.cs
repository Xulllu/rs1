namespace Market.Application.Modules.Events.Events.Queries.GetById;

public sealed class GetEventByIdQuery : IRequest<GetEventByIdQueryDto>
{
    public required Guid PublicId { get; init; }
}