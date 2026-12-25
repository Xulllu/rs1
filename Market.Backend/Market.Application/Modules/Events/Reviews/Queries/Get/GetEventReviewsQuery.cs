namespace Market.Application.Modules.Events.Reviews.Queries.Get;

public sealed class GetEventReviewsQuery : IRequest<List<GetEventReviewsQueryDto>>
{
    public required Guid PublicId { get; init; }
}