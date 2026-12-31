using Market.Application.Abstractions;
using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.TicketTypes.Commands.Update;

public sealed class UpdateTicketTypeCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateTicketTypeCommand, Unit>
{
    public async Task<Unit> Handle(UpdateTicketTypeCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var ticketType = await ctx.TicketTypes
            .Include(t => t.Event)
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (ticketType is null)
            throw new MarketNotFoundException($"Ticket type (PublicId={request.PublicId}) was not found.");

        if (!currentUser.IsAdmin && ticketType.Event.OrganizerId != currentUser.UserId.Value)
            throw new MarketForbiddenException("You do not have permission to update this ticket type.");

        // Optimistic concurrency: reject if RowVersion changed since client read it
        if (request.RowVersion is not null)
        {
            var currentRowVersion = Convert.ToBase64String(ticketType.RowVersion);
            if (!string.Equals(request.RowVersion, currentRowVersion, StringComparison.Ordinal))
            {
                throw new MarketBusinessRuleException("ticketType.concurrency",
                    "This ticket type was modified by another user. Please reload and try again.");
            }
        }

        ticketType.Name = request.Name.Trim();
        ticketType.Description = request.Description.TrimToNull();
        ticketType.PriceInBam = request.PriceInBam;
        ticketType.TotalQuantity = request.TotalQuantity;
        ticketType.MaxPerOrder = request.MaxPerOrder;
        ticketType.SaleStartUtc = request.SaleStartUtc?.AsUtc();
        ticketType.SaleEndUtc = request.SaleEndUtc?.AsUtc();
        ticketType.IsActive = request.IsActive;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}