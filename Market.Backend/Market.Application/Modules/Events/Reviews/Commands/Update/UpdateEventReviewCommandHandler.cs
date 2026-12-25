using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Reviews.Commands.Update;

public sealed class UpdateEventReviewCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateEventReviewCommand, Unit>
{
    public async Task<Unit> Handle(UpdateEventReviewCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var review = await ctx.EventReviews
            .Include(e => e.Event)
            .ThenInclude(x => x!.Reviews)
            .FirstOrDefaultAsync(r => r.Id == request.Id, ct);

        if (review is null)
            throw new MarketNotFoundException($"Review (ID={request.Id}) was not found.");

        if (review.UserId != currentUser.UserId.Value)
            throw new MarketForbiddenException("You can only edit your own review.");

        review.Rating = request.Rating;
        review.Comment = request.Comment.TrimToNull();

        review.Event!.RecalculateRating();
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}