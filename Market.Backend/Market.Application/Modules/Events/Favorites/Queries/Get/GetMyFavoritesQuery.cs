namespace Market.Application.Modules.Events.Favorites.Queries.Get;

public sealed class GetMyFavoritesQuery : IRequest<List<GetMyFavoritesQueryDto>>
{
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
}