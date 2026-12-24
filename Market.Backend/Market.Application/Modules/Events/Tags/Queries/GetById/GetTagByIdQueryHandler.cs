namespace Market.Application.Modules.Events.Tags.Queries.GetById;

public sealed class GetTagByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetTagByIdQuery, GetTagByIdQueryDto>
{
    public async Task<GetTagByIdQueryDto> Handle(GetTagByIdQuery request, CancellationToken ct)
    {
        var dto = await ctx.Tags
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetTagByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new MarketNotFoundException($"Tag (ID={request.Id}) was not found.");

        return dto;
    }
}