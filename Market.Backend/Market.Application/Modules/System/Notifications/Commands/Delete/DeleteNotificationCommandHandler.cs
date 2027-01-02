namespace Market.Application.Modules.System.Notifications.Commands.Delete;

public sealed class DeleteNotificationCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteNotificationCommand, Unit>
{
    public async Task<Unit> Handle(DeleteNotificationCommand request, CancellationToken ct)
    {
        if (!currentUser.IsAuthenticated)
            throw new MarketUnauthorizedException("You must be logged in.");

        var notification = await ctx.Notifications
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId && x.UserId == currentUser.UserId!.Value, ct);

        if (notification is null)
            throw new MarketNotFoundException($"Notification (PublicId={request.PublicId}) was not found.");

        ctx.Notifications.Remove(notification);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}