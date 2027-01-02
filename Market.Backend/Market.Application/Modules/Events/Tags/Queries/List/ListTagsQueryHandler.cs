using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Tags.Queries.List;

public sealed class ListTagsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListTagsQuery, PageResult<ListTagsQueryDto>>
{
    public async Task<PageResult<ListTagsQueryDto>> Handle(ListTagsQuery request, CancellationToken ct)
    {
        IQueryable<TagEntity> q = ctx.Tags.AsNoTracking();

        var search = request.Search.TrimToNull();
        if (search is not null)
            q = q.Where(x => x.Name.Contains(search) || x.Slug.Contains(search));

        bool desc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        q = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "slug" => desc
                ? q.OrderByDescending(x => x.Slug).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.Slug).ThenBy(x => x.Id),
            "id" => desc
                ? q.OrderByDescending(x => x.Id)
                : q.OrderBy(x => x.Id),
            _ => desc
                ? q.OrderByDescending(x => x.Name).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.Name).ThenBy(x => x.Id)
        };

        var projected = q.Select(x => new ListTagsQueryDto
        {
            Id = x.Id,
            PublicId = x.PublicId,
            Name = x.Name,
            Slug = x.Slug
        });

        return await PageResult<ListTagsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}