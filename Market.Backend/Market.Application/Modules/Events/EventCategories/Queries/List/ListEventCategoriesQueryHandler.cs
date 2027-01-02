using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.EventCategories.Queries.List;

public sealed class ListEventCategoriesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListEventCategoriesQuery, PageResult<ListEventCategoriesQueryDto>>
{
    public async Task<PageResult<ListEventCategoriesQueryDto>> Handle(ListEventCategoriesQuery request, CancellationToken ct)
    {
        IQueryable<EventCategoryEntity> q = ctx.EventCategories.AsNoTracking();

        var search = request.Search.TrimToNull();
        if (search is not null)
        {
            q = q.Where(x => x.Name.Contains(search) || x.Slug.Contains(search));
        }

        if (request.OnlyEnabled == true)
        {
            q = q.Where(x => x.IsEnabled);
        }

        bool desc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        q = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "slug" => desc
                ? q.OrderByDescending(x => x.Slug).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.Slug).ThenBy(x => x.Id),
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

        var projected = q.Select(x => new ListEventCategoriesQueryDto
        {
            Id = x.Id,
            PublicId = x.PublicId,
            Name = x.Name,
            Slug = x.Slug,
            IconName = x.IconName,
            IsEnabled = x.IsEnabled
        });

        return await PageResult<ListEventCategoriesQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}