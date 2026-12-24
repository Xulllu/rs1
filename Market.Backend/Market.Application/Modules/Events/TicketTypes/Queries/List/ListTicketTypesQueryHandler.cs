using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.TicketTypes.Queries.List;

public sealed class ListTicketTypesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListTicketTypesQuery, PageResult<ListTicketTypesQueryDto>>
{
    public async Task<PageResult<ListTicketTypesQueryDto>> Handle(ListTicketTypesQuery request, CancellationToken ct)
    {
        IQueryable<TicketTypeEntity> q = ctx.TicketTypes.AsNoTracking();

        if (request.EventPublicId.HasValue)
        {
            q = q.Where(x => x.Event.PublicId == request.EventPublicId.Value);
        }

        if (request.IsActive.HasValue)
        {
            q = q.Where(x => x.IsActive == request.IsActive.Value);
        }

        bool desc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        q = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "price" => desc
                ? q.OrderByDescending(x => x.PriceInBam).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.PriceInBam).ThenBy(x => x.Id),
            "name" => desc
                ? q.OrderByDescending(x => x.Name).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.Name).ThenBy(x => x.Id),
            "id" => desc
                ? q.OrderByDescending(x => x.Id)
                : q.OrderBy(x => x.Id),
            _ => desc
                ? q.OrderByDescending(x => x.PriceInBam).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.PriceInBam).ThenBy(x => x.Id)
        };

        var projected = q.Select(x => new ListTicketTypesQueryDto
        {
            PublicId = x.PublicId,
            Name = x.Name,
            Description = x.Description,
            PriceInBam = x.PriceInBam,
            TotalQuantity = x.TotalQuantity,
            SoldQuantity = x.SoldQuantity,
            AvailableQuantity = x.TotalQuantity - x.SoldQuantity,
            MaxPerOrder = x.MaxPerOrder,
            SaleStartUtc = x.SaleStartUtc,
            SaleEndUtc = x.SaleEndUtc,
            IsActive = x.IsActive
        });

        return await PageResult<ListTicketTypesQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}