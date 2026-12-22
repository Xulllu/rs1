namespace Market.Application.Modules.Geography.Cities.Commands.Update;

public sealed class UpdateCityCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateCityCommand, Unit>
{
    public async Task<Unit> Handle(UpdateCityCommand request, CancellationToken ct)
    {
        var city = await ctx.Cities
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (city is null)
            throw new MarketNotFoundException($"City (ID={request.Id}) was not found.");

        var name = request.Name.Trim();
        var countryCode = request.CountryCode.Trim().ToUpperInvariant();

        var duplicate = await ctx.Cities
            .AnyAsync(x => x.Id != request.Id && x.Name == name && x.CountryCode == countryCode, ct);

        if (duplicate)
            throw new MarketConflictException($"City '{name}' ({countryCode}) already exists.");

        city.Name = name;
        city.CountryCode = countryCode;
        city.IsEnabled = request.IsEnabled;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}