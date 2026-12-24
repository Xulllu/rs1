using Market.Application.Abstractions;

namespace Market.Application.Modules.Events.Banner.Commands.DeleteBanner;

public sealed class DeleteEventBannerCommandHandler(
    IAppDbContext ctx,
    IFileStorage fileStorage,
    IAppCurrentUser currentUser)
    : IRequestHandler<DeleteEventBannerCommand, Unit>
{
    public async Task<Unit> Handle(DeleteEventBannerCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var evt = await ctx.Events.FirstOrDefaultAsync(e => e.PublicId == request.PublicId, ct);
        if (evt is null)
            throw new MarketNotFoundException($"Event (PublicId={request.PublicId}) was not found.");

        if (!currentUser.IsAdmin && evt.OrganizerId != currentUser.UserId.Value)
            throw new MarketForbiddenException("You do not have permission to edit this event.");

        if (!string.IsNullOrWhiteSpace(evt.BannerImageUrl))
        {
            await fileStorage.DeleteAsync(evt.BannerImageUrl, ct);
            evt.BannerImageUrl = null;
            await ctx.SaveChangesAsync(ct);
        }

        return Unit.Value;
    }
}
