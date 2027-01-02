namespace Market.Application.Modules.System.Notifications.Commands.MarkRead;

public sealed class MarkNotificationReadCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<MarkNotificationReadCommand, Unit>
{
    public async Task<Unit> Handle(MarkNotificationReadCommand request, CancellationToken ct)
    {
        if (!currentUser.IsAuthenticated)
            throw new MarketUnauthorizedException("You must be logged in.");

        var notification = await ctx.Notifications
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId && x.UserId == currentUser.UserId!.Value, ct);

        if (notification is null)
            throw new MarketNotFoundException($"Notification (PublicId={request.PublicId}) was not found.");

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAtUtc = DateTime.UtcNow;
            await ctx.SaveChangesAsync(ct);
        }

        return Unit.Value;
    }
}