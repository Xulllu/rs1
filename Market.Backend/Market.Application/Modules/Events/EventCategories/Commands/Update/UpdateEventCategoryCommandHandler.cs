using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.EventCategories.Commands.Update;

public sealed class UpdateEventCategoryCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateEventCategoryCommand, Unit>
{
    public async Task<Unit> Handle(UpdateEventCategoryCommand request, CancellationToken ct)
    {
        var category = await ctx.EventCategories
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (category is null)
            throw new MarketNotFoundException($"Event category (PublicId={request.PublicId}) was not found.");

        var name = request.Name.Trim();
        var slug = request.Slug.TrimToNull()
            ?? SlugGenerator.Generate(name, EventCategoryEntity.Constraints.SlugMaxLength);

        if (string.IsNullOrEmpty(slug))
            throw new MarketBusinessRuleException("eventCategory.invalidSlug", "A valid slug could not be generated from the category name.");

        var duplicateSlug = await ctx.EventCategories
            .AnyAsync(x => x.PublicId != request.PublicId && x.Slug == slug, ct);

        if (duplicateSlug)
            throw new MarketConflictException($"Event category with slug '{slug}' already exists.");

        category.Name = name;
        category.Slug = slug;
        category.IconName = request.IconName.TrimToNull();
        category.IsEnabled = request.IsEnabled;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}