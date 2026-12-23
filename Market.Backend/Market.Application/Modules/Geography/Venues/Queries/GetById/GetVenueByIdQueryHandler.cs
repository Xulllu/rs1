namespace Market.Application.Modules.Geography.Venues.Queries.GetById;

public sealed class GetVenueByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetVenueByIdQuery, GetVenueByIdQueryDto>
{
    public async Task<GetVenueByIdQueryDto> Handle(GetVenueByIdQuery request, CancellationToken ct)
    {
        var dto = await ctx.Venues
            .AsNoTracking()
            .Where(x => x.PublicId == request.PublicId)
            .Select(x => new GetVenueByIdQueryDto
            {
                PublicId = x.PublicId,
                CityId = x.CityId,
                CityName = x.City!.Name,
                CountryCode = x.City.CountryCode,
                Name = x.Name,
                Address = x.Address,
                Capacity = x.Capacity,
                Latitude = x.Latitude,
                Longitude = x.Longitude,
                IsEnabled = x.IsEnabled
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new MarketNotFoundException($"Venue (PublicId={request.PublicId}) was not found.");

        return dto;
    }
}