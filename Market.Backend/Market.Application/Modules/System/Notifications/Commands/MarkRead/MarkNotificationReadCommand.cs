namespace Market.Application.Modules.System.Notifications.Commands.MarkRead;

public sealed class MarkNotificationReadCommand : IRequest<Unit>
{
    public required int Id { get; init; }
}