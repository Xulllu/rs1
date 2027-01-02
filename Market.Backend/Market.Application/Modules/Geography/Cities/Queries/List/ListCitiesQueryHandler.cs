using Market.Domain.Entities.Geography;

namespace Market.Application.Modules.Geography.Cities.Queries.List;

public sealed class ListCitiesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListCitiesQuery, PageResult<ListCitiesQueryDto>>
{
    public async Task<PageResult<ListCitiesQueryDto>> Handle(ListCitiesQuery request, CancellationToken ct)
    {
        IQueryable<CityEntity> q = ctx.Cities.AsNoTracking();

        var search = request.Search.TrimToNull();
        if (search is not null)
        {
            q = q.Where(x => x.Name.Contains(search));
        }

        var countryCode = request.CountryCode.TrimToNull()?.ToUpperInvariant();
        if (countryCode is not null)
        {
            q = q.Where(x => x.CountryCode == countryCode);
        }

        if (request.OnlyEnabled == true)
        {
            q = q.Where(x => x.IsEnabled);
        }

        bool desc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        q = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "countrycode" => desc
                ? q.OrderByDescending(x => x.CountryCode).ThenBy(x => x.Name)
                : q.OrderBy(x => x.CountryCode).ThenBy(x => x.Name),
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

        var projected = q.Select(x => new ListCitiesQueryDto
        {
            PublicId = x.PublicId,
            Name = x.Name,
            CountryCode = x.CountryCode,
            IsEnabled = x.IsEnabled
        });

        return await PageResult<ListCitiesQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}