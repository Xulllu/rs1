namespace Market.Application.Modules.Geography.Cities.Commands.Delete;

public sealed class DeleteCityCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteCityCommand, Unit>
{
    public async Task<Unit> Handle(DeleteCityCommand request, CancellationToken ct)
    {
        var city = await ctx.Cities
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (city is null)
            throw new MarketNotFoundException($"City (ID={request.Id}) was not found.");

        var hasVenues = await ctx.Venues
            .AnyAsync(v => v.CityId == request.Id, ct);

        if (hasVenues)
            throw new MarketConflictException("Cannot delete a city that has venues assigned.");

        ctx.Cities.Remove(city);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}