namespace Market.Application.Modules.Events.Tags.Queries.GetById;

public sealed class GetTagByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetTagByIdQuery, GetTagByIdQueryDto>
{
    public async Task<GetTagByIdQueryDto> Handle(GetTagByIdQuery request, CancellationToken ct)
    {
        var dto = await ctx.Tags
            .AsNoTracking()
            .Where(x => x.PublicId == request.PublicId)
            .Select(x => new GetTagByIdQueryDto
            {
                Id = x.Id,
                PublicId = x.PublicId,
                Name = x.Name,
                Slug = x.Slug
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new MarketNotFoundException($"Tag (PublicId={request.PublicId}) was not found.");

        return dto;
    }
}