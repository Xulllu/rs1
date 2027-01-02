using Market.Domain.Enums;

namespace Market.Application.Modules.Events.Events.Commands.Create;

public sealed class CreateEventCommand : IRequest<Guid>
{
    public required Guid CategoryPublicId { get; init; }
    public Guid? VenuePublicId { get; init; }
    public required string Title { get; init; }
    public string? Slug { get; init; }
    public required string Description { get; init; }
    public required DateTime StartUtc { get; init; }
    public required DateTime EndUtc { get; init; }
    public required bool IsOnline { get; init; }
    public string? OnlineMeetingUrl { get; init; }
    public EventStatusType Status { get; init; } = EventStatusType.Draft;
    public bool IsFeatured { get; init; }
    public List<int>? TagIds { get; init; }
}