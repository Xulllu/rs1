namespace Market.Application.Modules.Geography.Cities.Queries.GetById;

public sealed class GetCityByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetCityByIdQuery, GetCityByIdQueryDto>
{
    public async Task<GetCityByIdQueryDto> Handle(GetCityByIdQuery request, CancellationToken ct)
    {
        var dto = await ctx.Cities
            .AsNoTracking()
            .Where(x => x.PublicId == request.PublicId)
            .Select(x => new GetCityByIdQueryDto
            {
                Id = x.Id,
                PublicId = x.PublicId,
                Name = x.Name,
                CountryCode = x.CountryCode,
                IsEnabled = x.IsEnabled
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new MarketNotFoundException($"City (PublicId={request.PublicId}) was not found.");

        return dto;
    }
}