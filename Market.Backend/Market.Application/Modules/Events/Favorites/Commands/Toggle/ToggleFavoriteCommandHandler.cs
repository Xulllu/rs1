using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Favorites.Commands.Toggle;

public sealed class ToggleFavoriteCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ToggleFavoriteCommand, bool>
{
    public async Task<bool> Handle(ToggleFavoriteCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var evt = await ctx.Events
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (evt is null)
            throw new MarketNotFoundException($"Event (PublicId={request.PublicId}) was not found.");

        var existing = await ctx.EventFavorites
            .FirstOrDefaultAsync(f => f.UserId == currentUser.UserId.Value && f.EventId == evt.Id, ct);

        if (existing is not null)
        {
            ctx.EventFavorites.Remove(existing);
            await ctx.SaveChangesAsync(ct);
            return false; // removed
        }

        ctx.EventFavorites.Add(new EventFavoriteEntity
        {
            UserId = currentUser.UserId.Value,
            EventId = evt.Id
        });
        await ctx.SaveChangesAsync(ct);

        return true; // added
    }
}