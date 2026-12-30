namespace Market.Application.Modules.System.Notifications.Commands.Delete;

public sealed class DeleteNotificationCommand : IRequest<Unit>
{
    public required int Id { get; init; }
}