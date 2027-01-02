using Market.Domain.Entities.Geography;

namespace Market.Application.Modules.Geography.Cities.Commands.Create;

public sealed class CreateCityCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateCityCommand, Guid>
{
    public async Task<Guid> Handle(CreateCityCommand request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        var countryCode = request.CountryCode.Trim().ToUpperInvariant();

        var exists = await ctx.Cities
            .AnyAsync(x => x.Name == name && x.CountryCode == countryCode, ct);

        if (exists)
            throw new MarketConflictException($"City '{name}' ({countryCode}) already exists.");

        var city = new CityEntity
        {
            PublicId = Guid.NewGuid(),
            Name = name,
            CountryCode = countryCode,
            IsEnabled = request.IsEnabled
        };

        ctx.Cities.Add(city);
        await ctx.SaveChangesAsync(ct);

        return city.PublicId;
    }
}