namespace Market.Application.Modules.Events.EventCategories.Queries.GetById;

public sealed class GetEventCategoryByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetEventCategoryByIdQuery, GetEventCategoryByIdQueryDto>
{
    public async Task<GetEventCategoryByIdQueryDto> Handle(GetEventCategoryByIdQuery request, CancellationToken ct)
    {
        var dto = await ctx.EventCategories
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetEventCategoryByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                IconName = x.IconName,
                IsEnabled = x.IsEnabled
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new MarketNotFoundException($"Event category (ID={request.Id}) was not found.");

        return dto;
    }
}