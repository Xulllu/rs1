using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Reviews.Commands.Update;

public sealed class UpdateEventReviewCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }

    public required int Rating { get; init; }
    public string? Comment { get; init; }
}