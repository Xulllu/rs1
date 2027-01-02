namespace Market.Application.Modules.Geography.Cities.Commands.Delete;

public sealed class DeleteCityCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteCityCommand, Unit>
{
    public async Task<Unit> Handle(DeleteCityCommand request, CancellationToken ct)
    {
        var city = await ctx.Cities
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (city is null)
            throw new MarketNotFoundException($"City (PublicId={request.PublicId}) was not found.");

        var hasVenues = await ctx.Venues
            .AnyAsync(v => v.CityId == city.Id, ct);

        if (hasVenues)
            throw new MarketConflictException("Cannot delete a city that has venues assigned.");

        ctx.Cities.Remove(city);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}