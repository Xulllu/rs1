namespace Market.Application.Modules.System.Notifications.Commands.Delete;

public sealed class DeleteNotificationCommand : IRequest<Unit>
{
    public required Guid PublicId { get; init; }
}