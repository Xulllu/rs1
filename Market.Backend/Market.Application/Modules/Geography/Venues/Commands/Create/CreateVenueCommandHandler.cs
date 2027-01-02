using Market.Domain.Entities.Geography;

namespace Market.Application.Modules.Geography.Venues.Commands.Create;

public sealed class CreateVenueCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateVenueCommand, Guid>
{
    public async Task<Guid> Handle(CreateVenueCommand request, CancellationToken ct)
    {
        var city = await ctx.Cities
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.PublicId == request.CityPublicId, ct);

        if (city is null)
            throw new MarketNotFoundException($"City (PublicId={request.CityPublicId}) was not found.");

        if (!city.IsEnabled)
            throw new MarketBusinessRuleException("venue.disabledCity", $"City '{city.Name}' is disabled.");

        var name = request.Name.Trim();

        var duplicate = await ctx.Venues
            .AnyAsync(v => v.CityId == city.Id && v.Name == name, ct);

        if (duplicate)
            throw new MarketConflictException($"Venue '{name}' already exists in {city.Name}.");

        var venue = new VenueEntity
        {
            PublicId = Guid.NewGuid(),
            CityId = city.Id,
            Name = name,
            Address = request.Address.Trim(),
            Capacity = request.Capacity,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            IsEnabled = request.IsEnabled
        };

        ctx.Venues.Add(venue);
        await ctx.SaveChangesAsync(ct);

        return venue.PublicId;
    }
}