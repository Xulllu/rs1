namespace Market.Application.Modules.System.Notifications.Commands.Delete;

public sealed class DeleteNotificationCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteNotificationCommand, Unit>
{
    public async Task<Unit> Handle(DeleteNotificationCommand request, CancellationToken ct)
    {
        if (!currentUser.IsAuthenticated)
            throw new MarketUnauthorizedException("You must be logged in.");

        var notification = await ctx.Notifications
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == currentUser.UserId!.Value, ct);

        if (notification is null)
            throw new MarketNotFoundException($"Notification (ID={request.Id}) was not found.");

        ctx.Notifications.Remove(notification);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}