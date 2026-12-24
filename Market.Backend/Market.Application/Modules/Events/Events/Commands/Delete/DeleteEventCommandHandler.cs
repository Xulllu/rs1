namespace Market.Application.Modules.Events.Events.Commands.Delete;

public sealed class DeleteEventCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteEventCommand, Unit>
{
    public async Task<Unit> Handle(DeleteEventCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var evt = await ctx.Events
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (evt is null)
            throw new MarketNotFoundException($"Event (PublicId={request.PublicId}) was not found.");

        if (!currentUser.IsAdmin && evt.OrganizerId != currentUser.UserId.Value)
            throw new MarketForbiddenException("You do not have permission to delete this event.");

        var hasOrders = await ctx.OrderItems
            .AnyAsync(oi => oi.TicketType!.EventId == evt.Id, ct);

        if (hasOrders)
            throw new MarketConflictException("Cannot delete an event that has orders.");

        ctx.Events.Remove(evt);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}