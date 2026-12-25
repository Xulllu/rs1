using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Reviews.Commands.Create;

public sealed class CreateEventReviewCommand : IRequest<int>
{
    [JsonIgnore]
    public Guid PublicId { get; set; }

    public required int Rating { get; init; }
    public string? Comment { get; init; }
}