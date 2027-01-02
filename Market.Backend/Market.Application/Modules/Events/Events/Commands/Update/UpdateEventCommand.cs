using Market.Domain.Enums;

namespace Market.Application.Modules.Events.Events.Commands.Update;

public sealed class UpdateEventCommand : IRequest<Unit>
{
    [JsonIgnore]
    public Guid PublicId { get; set; }

    public required Guid CategoryPublicId { get; init; }
    public Guid? VenuePublicId { get; init; }
    public required string Title { get; init; }
    public string? Slug { get; init; }
    public required string Description { get; init; }
    public required DateTime StartUtc { get; init; }
    public required DateTime EndUtc { get; init; }
    public required bool IsOnline { get; init; }
    public string? OnlineMeetingUrl { get; init; }
    public EventStatusType Status { get; init; }
    public bool IsFeatured { get; init; }
    public List<int>? TagIds { get; init; }
}