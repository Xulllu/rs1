using System.IO;

namespace Market.Application.Modules.Events.Banner.Commands.UploadBanner;

public sealed class UploadEventBannerCommand : IRequest<string>
{
    public required Guid PublicId { get; init; }
    public required Stream Content { get; init; }
}
