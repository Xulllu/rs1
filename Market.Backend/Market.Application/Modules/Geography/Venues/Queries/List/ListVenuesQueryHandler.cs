using Market.Domain.Entities.Geography;

namespace Market.Application.Modules.Geography.Venues.Queries.List;

public sealed class ListVenuesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListVenuesQuery, PageResult<ListVenuesQueryDto>>
{
    public async Task<PageResult<ListVenuesQueryDto>> Handle(ListVenuesQuery request, CancellationToken ct)
    {
        IQueryable<VenueEntity> q = ctx.Venues.AsNoTracking();

        var search = request.Search.TrimToNull();
        if (search is not null)
        {
            q = q.Where(x =>
                x.Name.Contains(search) ||
                x.Address.Contains(search) ||
                x.City!.Name.Contains(search));
        }

        if (request.CityPublicId.HasValue)
        {
            var city = await ctx.Cities
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.PublicId == request.CityPublicId.Value, ct);

            if (city is null)
                throw new MarketNotFoundException($"City (PublicId={request.CityPublicId.Value}) was not found.");

            q = q.Where(x => x.CityId == city.Id);
        }

        var countryCode = request.CountryCode.TrimToNull()?.ToUpperInvariant();
        if (countryCode is not null)
            q = q.Where(x => x.City!.CountryCode == countryCode);

        if (request.MinCapacity.HasValue)
            q = q.Where(x => x.Capacity >= request.MinCapacity.Value);

        if (request.MaxCapacity.HasValue)
            q = q.Where(x => x.Capacity <= request.MaxCapacity.Value);

        if (request.OnlyEnabled == true)
            q = q.Where(x => x.IsEnabled);

        bool desc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        q = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "city" => desc
                ? q.OrderByDescending(x => x.City!.Name).ThenBy(x => x.Name)
                : q.OrderBy(x => x.City!.Name).ThenBy(x => x.Name),
            "capacity" => desc
                ? q.OrderByDescending(x => x.Capacity).ThenBy(x => x.Name)
                : q.OrderBy(x => x.Capacity).ThenBy(x => x.Name),
            "isenabled" => desc
                ? q.OrderByDescending(x => x.IsEnabled).ThenBy(x => x.Name)
                : q.OrderBy(x => x.IsEnabled).ThenBy(x => x.Name),
            "id" => desc
                ? q.OrderByDescending(x => x.Id)
                : q.OrderBy(x => x.Id),
            _ => desc
                ? q.OrderByDescending(x => x.Name).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.Name).ThenBy(x => x.Id)
        };

        var projected = q.Select(x => new ListVenuesQueryDto
        {
            PublicId = x.PublicId,
            CityId = x.CityId,
            CityName = x.City!.Name,
            CountryCode = x.City.CountryCode,
            Name = x.Name,
            Address = x.Address,
            Capacity = x.Capacity,
            Latitude = x.Latitude,
            Longitude = x.Longitude,
            IsEnabled = x.IsEnabled
        });

        return await PageResult<ListVenuesQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}