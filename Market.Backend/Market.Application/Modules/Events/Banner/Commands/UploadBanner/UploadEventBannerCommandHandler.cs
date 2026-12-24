using Market.Application.Common;
using Market.Application.Abstractions;

namespace Market.Application.Modules.Events.Banner.Commands.UploadBanner;

public sealed class UploadEventBannerCommandHandler(
    IAppDbContext ctx,
    IFileStorage fileStorage,
    IAppCurrentUser currentUser)
    : IRequestHandler<UploadEventBannerCommand, string>
{
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    public async Task<string> Handle(UploadEventBannerCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var evt = await ctx.Events.FirstOrDefaultAsync(e => e.PublicId == request.PublicId, ct);
        if (evt is null)
            throw new MarketNotFoundException($"Event (PublicId={request.PublicId}) was not found.");

        if (!currentUser.IsAdmin && evt.OrganizerId != currentUser.UserId.Value)
            throw new MarketForbiddenException("You do not have permission to edit this event.");

        if (request.Content.Length == 0)
            throw new MarketBusinessRuleException("banner.empty", "The uploaded file is empty.");

        if (request.Content.Length > MaxFileSize)
            throw new MarketBusinessRuleException("banner.tooLarge", "File size must not exceed 5 MB.");

        using var ms = new MemoryStream();
        await request.Content.CopyToAsync(ms, ct);

        var contentType = ImageFileSignature.DetectContentType(ms.ToArray());
        if (contentType is null)
            throw new MarketBusinessRuleException("banner.invalidType", "Only JPEG, PNG and WEBP images are allowed.");

        var extension = ImageFileSignature.GetFileExtension(contentType);
        var relativeUrl = await fileStorage.SaveAsync(ms, "events", extension, ct);

        if (!string.IsNullOrWhiteSpace(evt.BannerImageUrl))
        {
            try { await fileStorage.DeleteAsync(evt.BannerImageUrl, ct); } catch { /* ignore */ }
        }

        evt.BannerImageUrl = relativeUrl;
        await ctx.SaveChangesAsync(ct);

        return relativeUrl;
    }
}
