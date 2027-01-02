namespace Market.Application.Modules.Geography.Venues.Commands.Update;

public sealed class UpdateVenueCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateVenueCommand, Unit>
{
    public async Task<Unit> Handle(UpdateVenueCommand request, CancellationToken ct)
    {
        var venue = await ctx.Venues
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (venue is null)
            throw new MarketNotFoundException($"Venue (PublicId={request.PublicId}) was not found.");

        var city = await ctx.Cities
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.PublicId == request.CityPublicId, ct);

        if (city is null)
            throw new MarketNotFoundException($"City (PublicId={request.CityPublicId}) was not found.");

        if (!city.IsEnabled && venue.CityId != city.Id)
            throw new MarketBusinessRuleException("venue.disabledCity", $"City '{city.Name}' is disabled.");

        var name = request.Name.Trim();

        var duplicate = await ctx.Venues
            .AnyAsync(v => v.Id != venue.Id && v.CityId == city.Id && v.Name == name, ct);

        if (duplicate)
            throw new MarketConflictException($"Venue '{name}' already exists in {city.Name}.");

        venue.CityId = city.Id;
        venue.Name = name;
        venue.Address = request.Address.Trim();
        venue.Capacity = request.Capacity;
        venue.Latitude = request.Latitude;
        venue.Longitude = request.Longitude;
        venue.IsEnabled = request.IsEnabled;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}