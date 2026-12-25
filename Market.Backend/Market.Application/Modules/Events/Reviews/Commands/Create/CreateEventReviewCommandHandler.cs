using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Reviews.Commands.Create;

public sealed class CreateEventReviewCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateEventReviewCommand, int>
{
    public async Task<int> Handle(CreateEventReviewCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var evt = await ctx.Events
            .Include(x => x.Reviews)
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (evt is null)
            throw new MarketNotFoundException($"Event (PublicId={request.PublicId}) was not found.");

        var alreadyReviewed = await ctx.EventReviews
            .AnyAsync(r => r.EventId == evt.Id && r.UserId == currentUser.UserId.Value, ct);

        if (alreadyReviewed)
            throw new MarketConflictException("You have already reviewed this event.");

        var review = new EventReviewEntity
        {
            EventId = evt.Id,
            UserId = currentUser.UserId.Value,
            Rating = request.Rating,
            Comment = request.Comment.TrimToNull()
        };

        ctx.EventReviews.Add(review);
        await ctx.SaveChangesAsync(ct);

        evt.RecalculateRating();
        await ctx.SaveChangesAsync(ct);

        return review.Id;
    }
}