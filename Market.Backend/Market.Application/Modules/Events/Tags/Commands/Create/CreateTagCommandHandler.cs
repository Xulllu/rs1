using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Tags.Commands.Create;

public sealed class CreateTagCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateTagCommand, Guid>
{
    public async Task<Guid> Handle(CreateTagCommand request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        var slug = request.Slug.TrimToNull()
            ?? SlugGenerator.Generate(name, TagEntity.Constraints.SlugMaxLength);

        if (string.IsNullOrEmpty(slug))
            throw new MarketBusinessRuleException("tag.invalidSlug", "A valid slug could not be generated from the tag name.");

        var slugExists = await ctx.Tags.AnyAsync(x => x.Slug == slug, ct);
        if (slugExists)
            throw new MarketConflictException($"Tag with slug '{slug}' already exists.");

        var tag = new TagEntity
        {
            PublicId = Guid.NewGuid(),
            Name = name,
            Slug = slug
        };

        ctx.Tags.Add(tag);
        await ctx.SaveChangesAsync(ct);

        return tag.PublicId;
    }
}