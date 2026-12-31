using Market.Application.Abstractions;
using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.TicketTypes.Commands.Delete;

public sealed class DeleteTicketTypeCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteTicketTypeCommand, Unit>
{
    public async Task<Unit> Handle(DeleteTicketTypeCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var ticketType = await ctx.TicketTypes
            .Include(t => t.Event)
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (ticketType is null)
            throw new MarketNotFoundException($"Ticket type (PublicId={request.PublicId}) was not found.");

        if (!currentUser.IsAdmin && ticketType.Event.OrganizerId != currentUser.UserId.Value)
            throw new MarketForbiddenException("You do not have permission to delete this ticket type.");

        var hasOrderItems = await ctx.OrderItems
            .AnyAsync(oi => oi.TicketTypeId == ticketType.Id, ct);

        if (hasOrderItems)
            throw new MarketConflictException("Cannot delete a ticket type that has order items.");

        ctx.TicketTypes.Remove(ticketType);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}