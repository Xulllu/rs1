namespace Market.Application.Modules.Events.EventCategories.Queries.GetById;

public sealed class GetEventCategoryByIdQuery : IRequest<GetEventCategoryByIdQueryDto>
{
    public required Guid PublicId { get; init; }
}