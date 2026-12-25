namespace Market.Application.Modules.Events.Reviews.Queries.Get;

public sealed class GetEventReviewsQueryDto
{
    public required int Id { get; init; }
    public required string UserName { get; init; }
    public required int Rating { get; init; }
    public string? Comment { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}