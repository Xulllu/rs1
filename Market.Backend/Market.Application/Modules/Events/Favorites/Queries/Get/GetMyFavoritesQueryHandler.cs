using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Favorites.Queries.Get;

public sealed class GetMyFavoritesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetMyFavoritesQuery, List<GetMyFavoritesQueryDto>>
{
    public async Task<List<GetMyFavoritesQueryDto>> Handle(GetMyFavoritesQuery request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        IQueryable<EventFavoriteEntity> q = ctx.EventFavorites
            .Where(f => f.UserId == currentUser.UserId.Value)
            .Include(f => f.Event)
            .ThenInclude(e => e!.Venue)
            .ThenInclude(v => v!.City);

        bool desc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        q = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "title" => desc
                ? q.OrderByDescending(f => f.Event!.Title).ThenByDescending(f => f.Id)
                : q.OrderBy(f => f.Event!.Title).ThenBy(f => f.Id),
            "startutc" => desc
                ? q.OrderByDescending(f => f.Event!.StartUtc).ThenByDescending(f => f.Id)
                : q.OrderBy(f => f.Event!.StartUtc).ThenBy(f => f.Id),
            _ => desc
                ? q.OrderByDescending(f => f.CreatedAtUtc).ThenByDescending(f => f.Id)
                : q.OrderBy(f => f.CreatedAtUtc).ThenBy(f => f.Id)
        };

        return await q.Select(f => new GetMyFavoritesQueryDto
        {
            PublicId = f.Event!.PublicId,
            Title = f.Event.Title,
            Slug = f.Event.Slug,
            BannerImageUrl = f.Event.BannerImageUrl,
            StartUtc = f.Event.StartUtc,
            EndUtc = f.Event.EndUtc,
            CityName = f.Event.Venue!.City!.Name,
            VenueName = f.Event.Venue.Name,
            MinTicketPriceInBam = f.Event.TicketTypes
                .Where(t => t.IsActive)
                .Select(t => (decimal?)t.PriceInBam)
                .Min()
        }).ToListAsync(ct);
    }
}