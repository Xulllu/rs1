using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Events.Commands.Update;

public sealed class UpdateEventCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateEventCommand, Unit>
{
    public async Task<Unit> Handle(UpdateEventCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var evt = await ctx.Events
            .Include(x => x.EventTags)
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId, ct);

        if (evt is null)
            throw new MarketNotFoundException($"Event (PublicId={request.PublicId}) was not found.");

        if (!currentUser.IsAdmin && evt.OrganizerId != currentUser.UserId.Value)
            throw new MarketForbiddenException("You do not have permission to edit this event.");

        var category = await ctx.EventCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.PublicId == request.CategoryPublicId, ct);

        if (category is null)
            throw new MarketNotFoundException($"EventCategory (PublicId={request.CategoryPublicId}) was not found.");

        if (!category.IsEnabled && evt.CategoryId != category.Id)
            throw new MarketBusinessRuleException("event.disabledCategory", $"Category '{category.Name}' is disabled.");

        int? venueId = null;
        if (!request.IsOnline)
        {
            var venue = await ctx.Venues
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.PublicId == request.VenuePublicId!.Value, ct);

            if (venue is null)
                throw new MarketNotFoundException($"Venue (PublicId={request.VenuePublicId}) was not found.");

            if (!venue.IsEnabled && evt.VenueId != venue.Id)
                throw new MarketBusinessRuleException("event.disabledVenue", $"Venue '{venue.Name}' is disabled.");

            venueId = venue.Id;
        }

        var title = request.Title.Trim();
        var titleExists = await ctx.Events.AnyAsync(e => e.Id != evt.Id && e.Title == title, ct);
        if (titleExists)
            throw new MarketConflictException($"An event with title '{title}' already exists.");

        var slug = request.Slug.TrimToNull()
            ?? SlugGenerator.Generate(title, EventEntity.Constraints.SlugMaxLength);

        if (string.IsNullOrEmpty(slug))
            throw new MarketBusinessRuleException("event.invalidSlug", "A valid slug could not be generated from the event title.");

        var slugExists = await ctx.Events.AnyAsync(e => e.Id != evt.Id && e.Slug == slug, ct);
        if (slugExists)
            throw new MarketConflictException($"An event with slug '{slug}' already exists.");

        var requestedTagIds = request.TagIds?.Distinct().ToHashSet() ?? [];
        if (requestedTagIds.Count > 0)
        {
            var existingCount = await ctx.Tags.CountAsync(t => requestedTagIds.Contains(t.Id), ct);
            if (existingCount != requestedTagIds.Count)
                throw new MarketNotFoundException("One or more specified TagIds were not found.");
        }

        evt.CategoryId = category.Id;
        evt.VenueId = venueId;
        evt.Title = title;
        evt.Slug = slug;
        evt.Description = request.Description.Trim();
        evt.StartUtc = request.StartUtc.AsUtc();
        evt.EndUtc = request.EndUtc.AsUtc();
        evt.IsOnline = request.IsOnline;
        evt.OnlineMeetingUrl = request.IsOnline ? request.OnlineMeetingUrl.TrimToNull() : null;
        evt.Status = request.Status;

        if (currentUser.IsAdmin)
            evt.IsFeatured = request.IsFeatured;

        // Sync EventTags
        var toRemove = evt.EventTags.Where(et => !requestedTagIds.Contains(et.TagId)).ToList();
        foreach (var item in toRemove)
            ctx.EventTags.Remove(item);

        var existingTagIds = evt.EventTags.Select(et => et.TagId).ToHashSet();
        foreach (var tagId in requestedTagIds.Where(id => !existingTagIds.Contains(id)))
            evt.EventTags.Add(new EventTagEntity { EventId = evt.Id, TagId = tagId });

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}