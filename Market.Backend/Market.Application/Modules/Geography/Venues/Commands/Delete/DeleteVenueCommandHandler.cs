namespace Market.Application.Modules.Geography.Venues.Commands.Delete;

public sealed class DeleteVenueCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteVenueCommand, Unit>
{
    public async Task<Unit> Handle(DeleteVenueCommand request, CancellationToken ct)
    {
        var venue = await ctx.Venues
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (venue is null)
            throw new MarketNotFoundException($"Venue (PublicId={request.PublicId}) was not found.");

        var hasEvents = await ctx.Events
            .AnyAsync(e => e.VenueId == venue.Id, ct);

        if (hasEvents)
            throw new MarketConflictException("Cannot delete a venue that has events assigned.");

        ctx.Venues.Remove(venue);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}