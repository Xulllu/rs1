using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Events.Commands.Create;

public sealed class CreateEventCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateEventCommand, Guid>
{
    public async Task<Guid> Handle(CreateEventCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var category = await ctx.EventCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.PublicId == request.CategoryPublicId, ct);

        if (category is null)
            throw new MarketNotFoundException($"EventCategory (PublicId={request.CategoryPublicId}) was not found.");

        if (!category.IsEnabled)
            throw new MarketBusinessRuleException("event.disabledCategory", $"Category '{category.Name}' is disabled.");

        int? venueId = null;
        if (!request.IsOnline)
        {
            var venue = await ctx.Venues
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.PublicId == request.VenuePublicId!.Value, ct);

            if (venue is null)
                throw new MarketNotFoundException($"Venue (PublicId={request.VenuePublicId}) was not found.");

            if (!venue.IsEnabled)
                throw new MarketBusinessRuleException("event.disabledVenue", $"Venue '{venue.Name}' is disabled.");

            venueId = venue.Id;
        }

        var title = request.Title.Trim();
        var titleExists = await ctx.Events.AnyAsync(e => e.Title == title, ct);
        if (titleExists)
            throw new MarketConflictException($"An event with title '{title}' already exists.");

        var slug = request.Slug.TrimToNull()
            ?? SlugGenerator.Generate(title, EventEntity.Constraints.SlugMaxLength);

        if (string.IsNullOrEmpty(slug))
            throw new MarketBusinessRuleException("event.invalidSlug", "A valid slug could not be generated from the event title.");

        var slugExists = await ctx.Events.AnyAsync(e => e.Slug == slug, ct);
        if (slugExists)
            throw new MarketConflictException($"An event with slug '{slug}' already exists.");

        var tagIds = request.TagIds?.Distinct().ToList() ?? [];
        if (tagIds.Count > 0)
        {
            var existingCount = await ctx.Tags.CountAsync(t => tagIds.Contains(t.Id), ct);
            if (existingCount != tagIds.Count)
                throw new MarketNotFoundException("One or more specified TagIds were not found.");
        }

        var evt = new EventEntity
        {
            PublicId = Guid.NewGuid(),
            OrganizerId = currentUser.UserId.Value,
            CategoryId = category.Id,
            VenueId = venueId,
            Title = title,
            Slug = slug,
            Description = request.Description.Trim(),
            StartUtc = request.StartUtc.AsUtc(),
            EndUtc = request.EndUtc.AsUtc(),
            IsOnline = request.IsOnline,
            OnlineMeetingUrl = request.IsOnline ? request.OnlineMeetingUrl.TrimToNull() : null,
            Status = request.Status,
            IsFeatured = currentUser.IsAdmin && request.IsFeatured
        };

        foreach (var tagId in tagIds)
        {
            evt.EventTags.Add(new EventTagEntity { TagId = tagId });
        }

        ctx.Events.Add(evt);
        await ctx.SaveChangesAsync(ct);

        return evt.PublicId;
    }
}