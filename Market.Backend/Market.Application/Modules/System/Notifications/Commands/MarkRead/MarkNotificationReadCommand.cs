namespace Market.Application.Modules.System.Notifications.Commands.MarkRead;

public sealed class MarkNotificationReadCommand : IRequest<Unit>
{
    public required Guid PublicId { get; init; }
}