namespace Market.Application.Modules.Events.Favorites.Commands.Toggle;

public sealed class ToggleFavoriteCommand : IRequest<bool>
{
    public required Guid PublicId { get; init; }
}