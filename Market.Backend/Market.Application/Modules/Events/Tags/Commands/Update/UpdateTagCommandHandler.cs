using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Tags.Commands.Update;

public sealed class UpdateTagCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateTagCommand, Unit>
{
    public async Task<Unit> Handle(UpdateTagCommand request, CancellationToken ct)
    {
        var tag = await ctx.Tags.FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);
        if (tag is null)
            throw new MarketNotFoundException($"Tag (PublicId={request.PublicId}) was not found.");

        var name = request.Name.Trim();
        var slug = request.Slug.TrimToNull()
            ?? SlugGenerator.Generate(name, TagEntity.Constraints.SlugMaxLength);

        if (string.IsNullOrEmpty(slug))
            throw new MarketBusinessRuleException("tag.invalidSlug", "A valid slug could not be generated from the tag name.");

        var duplicate = await ctx.Tags.AnyAsync(x => x.PublicId != request.PublicId && x.Slug == slug, ct);
        if (duplicate)
            throw new MarketConflictException($"Tag with slug '{slug}' already exists.");

        tag.Name = name;
        tag.Slug = slug;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}