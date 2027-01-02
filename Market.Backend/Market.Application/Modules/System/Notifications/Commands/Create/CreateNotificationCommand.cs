using Market.Domain.Enums;

namespace Market.Application.Modules.System.Notifications.Commands.Create;

public sealed class CreateNotificationCommand : IRequest<Guid>
{
    public required int UserId { get; init; }
    public required NotificationType Type { get; init; }
    public required string Title { get; init; }
    public required string Message { get; init; }
    public Guid? RelatedEventPublicId { get; init; }
}