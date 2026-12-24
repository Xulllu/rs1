namespace Market.Application.Modules.Events.TicketTypes.Commands.Delete;

public sealed class DeleteTicketTypeCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteTicketTypeCommand, Unit>
{
    public async Task<Unit> Handle(DeleteTicketTypeCommand request, CancellationToken ct)
    {
        var ticketType = await ctx.TicketTypes
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (ticketType is null)
            throw new MarketNotFoundException($"Ticket type (PublicId={request.PublicId}) was not found.");

        var hasOrderItems = await ctx.OrderItems
            .AnyAsync(oi => oi.TicketTypeId == ticketType.Id, ct);

        if (hasOrderItems)
            throw new MarketConflictException("Cannot delete a ticket type that has order items.");

        ctx.TicketTypes.Remove(ticketType);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}