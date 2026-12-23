using Market.Domain.Entities.Geography;

namespace Market.Application.Modules.Geography.Cities.Queries.Lookup;

public sealed class LookupCitiesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<LookupCitiesQuery, List<LookupCitiesQueryDto>>
{
    public async Task<List<LookupCitiesQueryDto>> Handle(LookupCitiesQuery request, CancellationToken ct)
    {
        IQueryable<CityEntity> q = ctx.Cities.AsNoTracking();

        if (request.OnlyEnabled)
            q = q.Where(x => x.IsEnabled);

        var countryCode = request.CountryCode.TrimToNull()?.ToUpperInvariant();
        if (countryCode is not null)
            q = q.Where(x => x.CountryCode == countryCode);

        var search = request.Search.TrimToNull();
        if (search is not null)
            q = q.Where(x => x.Name.Contains(search));

        int limit = Math.Clamp(request.Limit, 1, 50);
        //Protects API from abuse or bugs. Even if someone sends
        //?limit=10000 or ?limit=-5, Math.Clamp forces the limit to stay between 1 and 50.
        return await q
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Take(limit)
            .Select(x => new LookupCitiesQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                CountryCode = x.CountryCode
            })
            .ToListAsync(ct);
    }
}