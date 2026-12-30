using Market.Domain.Entities.System;

namespace Market.Application.Modules.System.Notifications.Commands.Create;

public sealed class CreateNotificationCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateNotificationCommand, int>
{
    public async Task<int> Handle(CreateNotificationCommand request, CancellationToken ct)
    {
        var notification = new NotificationEntity
        {
            UserId = request.UserId,
            Type = request.Type,
            Title = request.Title.Trim(),
            Message = request.Message.Trim(),
            RelatedEventId = request.RelatedEventId,
            IsRead = false
        };

        ctx.Notifications.Add(notification);
        await ctx.SaveChangesAsync(ct);

        return notification.Id;
    }
}