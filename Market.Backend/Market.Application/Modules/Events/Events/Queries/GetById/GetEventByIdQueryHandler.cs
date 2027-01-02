using Market.Domain.Enums;

namespace Market.Application.Modules.Events.Events.Queries.GetById;

public sealed class GetEventByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetEventByIdQuery, GetEventByIdQueryDto>
{
    public async Task<GetEventByIdQueryDto> Handle(GetEventByIdQuery request, CancellationToken ct)
    {
        var dto = await ctx.Events
            .AsNoTracking()
            .Where(x => x.PublicId == request.PublicId)
            .Select(x => new GetEventByIdQueryDto
            {
                Id = x.Id,
                PublicId = x.PublicId,
                Title = x.Title,
                Slug = x.Slug,
                Description = x.Description,
                BannerImageUrl = x.BannerImageUrl,
                StartUtc = x.StartUtc,
                EndUtc = x.EndUtc,
                IsOnline = x.IsOnline,
                OnlineMeetingUrl = x.OnlineMeetingUrl,
                Status = x.Status,
                IsFeatured = x.IsFeatured,
                AverageRating = x.AverageRating,
                ReviewCount = x.ReviewCount,
                OrganizerId = x.OrganizerId,
                OrganizerName = x.Organizer!.Firstname + " " + x.Organizer.Lastname,
                CategoryId = x.CategoryId,
                CategoryName = x.Category!.Name,
                VenuePublicId = x.Venue != null ? x.Venue.PublicId : null,
                VenueName = x.Venue != null ? x.Venue.Name : null,
                VenueAddress = x.Venue != null ? x.Venue.Address : null,
                CityName = x.Venue != null ? x.Venue.City!.Name : null,
                Tags = x.EventTags.Select(et => new EventTagDto
                {
                    Id = et.TagId,
                    Name = et.Tag!.Name,
                    Slug = et.Tag.Slug
                }).ToList(),
                TicketTypes = x.TicketTypes
                    .OrderBy(t => t.PriceInBam)
                    .Select(t => new EventTicketTypeDto
                    {
                        PublicId = t.PublicId,
                        Name = t.Name,
                        Description = t.Description,
                        PriceInBam = t.PriceInBam,
                        TotalQuantity = t.TotalQuantity,
                        SoldQuantity = t.SoldQuantity,
                        AvailableQuantity = t.TotalQuantity - t.SoldQuantity,
                        MaxPerOrder = t.MaxPerOrder,
                        SaleStartUtc = t.SaleStartUtc,
                        SaleEndUtc = t.SaleEndUtc,
                        IsActive = t.IsActive
                    }).ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new MarketNotFoundException($"Event (PublicId={request.PublicId}) was not found.");

        if (dto.Status != EventStatusType.Published
            && !currentUser.IsAdmin
            && dto.OrganizerId != currentUser.UserId)
        {
            throw new MarketNotFoundException($"Event (PublicId={request.PublicId}) was not found.");
        }

        return dto;
    }
}