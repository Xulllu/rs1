namespace Market.Application.Modules.Events.Reviews.Commands.Delete;

public sealed class DeleteEventReviewCommand : IRequest<Unit>
{
    public required int Id { get; init; }
}