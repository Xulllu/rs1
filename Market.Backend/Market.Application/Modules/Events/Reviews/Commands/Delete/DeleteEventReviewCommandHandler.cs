namespace Market.Application.Modules.Events.Reviews.Commands.Delete;

public sealed class DeleteEventReviewCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteEventReviewCommand, Unit>
{
    public async Task<Unit> Handle(DeleteEventReviewCommand request, CancellationToken ct)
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
            throw new MarketForbiddenException("You can only delete your own review.");

        var evt = review.Event!;

        ctx.EventReviews.Remove(review);
        await ctx.SaveChangesAsync(ct);

        evt.RecalculateRating();
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}