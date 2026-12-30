namespace Market.Application.Modules.System.Notifications.Commands.MarkAllRead;

public sealed class MarkAllNotificationsReadCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<MarkAllNotificationsReadCommand, int>
{
    public async Task<int> Handle(MarkAllNotificationsReadCommand request, CancellationToken ct)
    {
        if (!currentUser.IsAuthenticated)
            throw new MarketUnauthorizedException("You must be logged in.");

        var unread = await ctx.Notifications
            .Where(x => x.UserId == currentUser.UserId!.Value && !x.IsRead)
            .ToListAsync(ct);

        foreach (var n in unread)
        {
            n.IsRead = true;
            n.ReadAtUtc = DateTime.UtcNow;
        }

        await ctx.SaveChangesAsync(ct);

        return unread.Count;
    }
}