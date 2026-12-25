namespace Market.Application.Modules.Events.Banner.Commands.Delete;

public sealed class DeleteEventBannerCommand : IRequest<Unit>
{
    public required Guid PublicId { get; init; }
}
