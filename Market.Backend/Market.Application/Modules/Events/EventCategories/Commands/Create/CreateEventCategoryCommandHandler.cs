using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.EventCategories.Commands.Create;

public sealed class CreateEventCategoryCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateEventCategoryCommand, Guid>
{
    public async Task<Guid> Handle(CreateEventCategoryCommand request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        var slug = request.Slug.TrimToNull()
            ?? SlugGenerator.Generate(name, EventCategoryEntity.Constraints.SlugMaxLength);

        if (string.IsNullOrEmpty(slug))
            throw new MarketBusinessRuleException("eventCategory.invalidSlug", "A valid slug could not be generated from the category name.");

        var slugExists = await ctx.EventCategories
            .AnyAsync(x => x.Slug == slug, ct);

        if (slugExists)
            throw new MarketConflictException($"Event category with slug '{slug}' already exists.");

        var category = new EventCategoryEntity
        {
            PublicId = Guid.NewGuid(),
            Name = name,
            Slug = slug,
            IconName = request.IconName.TrimToNull(),
            IsEnabled = request.IsEnabled
        };

        ctx.EventCategories.Add(category);
        await ctx.SaveChangesAsync(ct);

        return category.PublicId;
    }
}