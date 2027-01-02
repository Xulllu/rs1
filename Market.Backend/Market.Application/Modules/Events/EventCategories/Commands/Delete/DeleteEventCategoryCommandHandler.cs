namespace Market.Application.Modules.Events.EventCategories.Commands.Delete;

public sealed class DeleteEventCategoryCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteEventCategoryCommand, Unit>
{
    public async Task<Unit> Handle(DeleteEventCategoryCommand request, CancellationToken ct)
    {
        var category = await ctx.EventCategories
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (category is null)
            throw new MarketNotFoundException($"Event category (PublicId={request.PublicId}) was not found.");

        var hasEvents = await ctx.Events
            .AnyAsync(e => e.CategoryId == category.Id, ct);

        if (hasEvents)
            throw new MarketConflictException("Cannot delete an event category that has events assigned.");

        ctx.EventCategories.Remove(category);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}