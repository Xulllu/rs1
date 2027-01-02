using Market.Domain.Entities.Events;
using Market.Domain.Enums;

namespace Market.Application.Modules.Events.Events.Queries.List;

public sealed class ListEventsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListEventsQuery, PageResult<ListEventsQueryDto>>
{
    public async Task<PageResult<ListEventsQueryDto>> Handle(ListEventsQuery request, CancellationToken ct)
    {
        IQueryable<EventEntity> q = ctx.Events.AsNoTracking();

        if (request.OnlyMine)
        {
            if (currentUser.UserId is null)
                throw new MarketUnauthorizedException("Authentication is required.");

            q = q.Where(x => x.OrganizerId == currentUser.UserId.Value);
            if (request.Status.HasValue)
                q = q.Where(x => x.Status == request.Status.Value);
        }
        else if (currentUser.IsAdmin && request.Status.HasValue)
        {
            q = q.Where(x => x.Status == request.Status.Value);
        }
        else if (!currentUser.IsAdmin)
        {
            // Public/non-admin listing only exposes Published events unless OnlyMine is used
            q = q.Where(x => x.Status == EventStatusType.Published);
        }

        var search = request.Search.TrimToNull();
        if (search is not null)
        {
            q = q.Where(x =>
                x.Title.Contains(search) ||
                x.Description.Contains(search) ||
                (x.Venue != null && x.Venue.Name.Contains(search)));
        }

        if (request.CategoryId.HasValue)
            q = q.Where(x => x.CategoryId == request.CategoryId.Value);

        if (request.CityId.HasValue)
            q = q.Where(x => x.Venue != null && x.Venue.CityId == request.CityId.Value);

        if (request.VenuePublicId.HasValue)
            q = q.Where(x => x.Venue != null && x.Venue.PublicId == request.VenuePublicId.Value);

        if (request.TagId.HasValue)
            q = q.Where(x => x.EventTags.Any(et => et.TagId == request.TagId.Value));

        if (request.IsOnline.HasValue)
            q = q.Where(x => x.IsOnline == request.IsOnline.Value);

        if (request.IsFeatured.HasValue)
            q = q.Where(x => x.IsFeatured == request.IsFeatured.Value);

        if (request.MinPriceInBam.HasValue)
            q = q.Where(x => x.TicketTypes
                .Any(t => t.IsActive && t.PriceInBam >= request.MinPriceInBam.Value));

        if (request.MaxPriceInBam.HasValue)
            q = q.Where(x => x.TicketTypes
                .Any(t => t.IsActive && t.PriceInBam <= request.MaxPriceInBam.Value));

        if (request.HasAvailableTickets == true)
            q = q.Where(x => x.TicketTypes
                .Any(t => t.IsActive && (t.TotalQuantity - t.SoldQuantity) > 0));

        if (request.FromUtc.HasValue)
            q = q.Where(x => x.EndUtc >= request.FromUtc.Value.AsUtc());

        if (request.ToUtc.HasValue)
            q = q.Where(x => x.StartUtc <= request.ToUtc.Value.AsUtc());

        bool desc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        q = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "title" => desc
                ? q.OrderByDescending(x => x.Title).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.Title).ThenBy(x => x.Id),
            "createdat" => desc
                ? q.OrderByDescending(x => x.CreatedAtUtc).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.CreatedAtUtc).ThenBy(x => x.Id),
            "id" => desc
                ? q.OrderByDescending(x => x.Id)
                : q.OrderBy(x => x.Id),
            _ => desc
                ? q.OrderByDescending(x => x.StartUtc).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.StartUtc).ThenBy(x => x.Id)
        };

        var projected = q.Select(x => new ListEventsQueryDto
        {
            PublicId = x.PublicId,
            Title = x.Title,
            Slug = x.Slug,
            BannerImageUrl = x.BannerImageUrl,
            StartUtc = x.StartUtc,
            EndUtc = x.EndUtc,
            IsOnline = x.IsOnline,
            Status = x.Status,
            IsFeatured = x.IsFeatured,
            AverageRating = x.AverageRating,
            ReviewCount = x.ReviewCount,
            CategoryId = x.CategoryId,
            CategoryName = x.Category!.Name,
            VenuePublicId = x.Venue != null ? x.Venue.PublicId : null,
            VenueName = x.Venue != null ? x.Venue.Name : null,
            CityName = x.Venue != null ? x.Venue.City!.Name : null,
            MinTicketPriceInBam = x.TicketTypes
                .Where(t => t.IsActive)
                .Select(t => (decimal?)t.PriceInBam)
                .Min(),
            Tags = x.EventTags.Select(et => et.Tag!.Name).ToList()
        });

        return await PageResult<ListEventsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}