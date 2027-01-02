namespace Market.Application.Modules.Events.Tags.Commands.Delete;

public sealed class DeleteTagCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteTagCommand, Unit>
{
    public async Task<Unit> Handle(DeleteTagCommand request, CancellationToken ct)
    {
        var tag = await ctx.Tags.FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);
        if (tag is null)
            throw new MarketNotFoundException($"Tag (PublicId={request.PublicId}) was not found.");

        var inUse = await ctx.EventTags.AnyAsync(et => et.TagId == tag.Id, ct);
        if (inUse)
            throw new MarketConflictException("Cannot delete a tag that is assigned to events.");

        ctx.Tags.Remove(tag);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}