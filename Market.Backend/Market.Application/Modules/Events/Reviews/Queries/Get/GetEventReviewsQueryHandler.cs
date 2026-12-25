using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Reviews.Queries.Get;

public sealed class GetEventReviewsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetEventReviewsQuery, List<GetEventReviewsQueryDto>>
{
    public async Task<List<GetEventReviewsQueryDto>> Handle(GetEventReviewsQuery request, CancellationToken ct)
    {
        var evt = await ctx.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (evt is null)
            throw new MarketNotFoundException($"Event (PublicId={request.PublicId}) was not found.");

        return await ctx.EventReviews
            .AsNoTracking()
            .Where(r => r.EventId == evt.Id)
            .OrderByDescending(r => r.CreatedAtUtc)
            .Select(r => new GetEventReviewsQueryDto
            {
                Id = r.Id,
                UserName = r.User!.Firstname + " " + r.User.Lastname,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAtUtc = r.CreatedAtUtc
            })
            .ToListAsync(ct);
    }
}