namespace Market.Application.Modules.Events.EventCategories.Queries.GetById;

public sealed class GetEventCategoryByIdQuery : IRequest<GetEventCategoryByIdQueryDto>
{
    public required int Id { get; init; }
}