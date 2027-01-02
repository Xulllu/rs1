using Market.Domain.Entities.System;

namespace Market.Application.Modules.System.Notifications.Commands.Create;

public sealed class CreateNotificationCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateNotificationCommand, Guid>
{
    public async Task<Guid> Handle(CreateNotificationCommand request, CancellationToken ct)
    {
        int? relatedEventId = null;
        if (request.RelatedEventPublicId is not null)
        {
            var relatedEvent = await ctx.Events
                .FirstOrDefaultAsync(e => e.PublicId == request.RelatedEventPublicId, ct);
            if (relatedEvent is null)
                throw new MarketNotFoundException($"Related event (PublicId={request.RelatedEventPublicId}) was not found.");
            relatedEventId = relatedEvent.Id;
        }

        var notification = new NotificationEntity
        {
            PublicId = Guid.NewGuid(),
            UserId = request.UserId,
            Type = request.Type,
            Title = request.Title.Trim(),
            Message = request.Message.Trim(),
            RelatedEventId = relatedEventId,
            IsRead = false
        };

        ctx.Notifications.Add(notification);
        await ctx.SaveChangesAsync(ct);

        return notification.PublicId;
    }
}