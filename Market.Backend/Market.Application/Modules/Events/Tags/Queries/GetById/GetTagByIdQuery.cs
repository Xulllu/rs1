namespace Market.Application.Modules.Events.Tags.Queries.GetById;

public sealed class GetTagByIdQuery : IRequest<GetTagByIdQueryDto>
{
    public required Guid PublicId { get; init; }
}