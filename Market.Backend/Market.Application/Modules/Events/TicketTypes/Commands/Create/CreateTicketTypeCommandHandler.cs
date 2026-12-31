using Market.Application.Abstractions;
using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.TicketTypes.Commands.Create;

public sealed class CreateTicketTypeCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateTicketTypeCommand, Guid>
{
    public async Task<Guid> Handle(CreateTicketTypeCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var evt = await ctx.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.PublicId == request.EventPublicId, ct);

        if (evt is null)
            throw new MarketNotFoundException($"Event (PublicId={request.EventPublicId}) was not found.");

        if (!currentUser.IsAdmin && evt.OrganizerId != currentUser.UserId.Value)
            throw new MarketForbiddenException("You do not have permission to add ticket types to this event.");

        var ticketType = new TicketTypeEntity
        {
            EventId = evt.Id,
            Name = request.Name.Trim(),
            Description = request.Description.TrimToNull(),
            PriceInBam = request.PriceInBam,
            TotalQuantity = request.TotalQuantity,
            SoldQuantity = 0,
            MaxPerOrder = request.MaxPerOrder,
            SaleStartUtc = request.SaleStartUtc?.AsUtc(),
            SaleEndUtc = request.SaleEndUtc?.AsUtc(),
            IsActive = request.IsActive
        };

        ctx.TicketTypes.Add(ticketType);
        await ctx.SaveChangesAsync(ct);

        return ticketType.PublicId;
    }
}