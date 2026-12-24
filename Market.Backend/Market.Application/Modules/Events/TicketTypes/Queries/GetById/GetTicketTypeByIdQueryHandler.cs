namespace Market.Application.Modules.Events.TicketTypes.Queries.GetById;

public sealed class GetTicketTypeByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetTicketTypeByIdQuery, GetTicketTypeByIdQueryDto>
{
    public async Task<GetTicketTypeByIdQueryDto> Handle(GetTicketTypeByIdQuery request, CancellationToken ct)
    {
        var dto = await ctx.TicketTypes
            .AsNoTracking()
            .Where(x => x.PublicId == request.PublicId)
            .Select(x => new GetTicketTypeByIdQueryDto
            {
                PublicId = x.PublicId,
                EventPublicId = x.Event.PublicId,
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
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new MarketNotFoundException($"Ticket type (PublicId={request.PublicId}) was not found.");

        return dto;
    }
}