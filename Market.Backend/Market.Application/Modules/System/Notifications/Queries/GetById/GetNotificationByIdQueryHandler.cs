namespace Market.Application.Modules.System.Notifications.Queries.GetById;

public sealed class GetNotificationByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetNotificationByIdQuery, GetNotificationByIdQueryDto>
{
    public async Task<GetNotificationByIdQueryDto> Handle(GetNotificationByIdQuery request, CancellationToken ct)
    {
        if (!currentUser.IsAuthenticated)
            throw new MarketUnauthorizedException("You must be logged in to view notifications.");

        var dto = await ctx.Notifications
            .AsNoTracking()
            .Where(x => x.Id == request.Id && x.UserId == currentUser.UserId!.Value)
            .Select(x => new GetNotificationByIdQueryDto
            {
                Id = x.Id,
                Type = x.Type,
                Title = x.Title,
                Message = x.Message,
                IsRead = x.IsRead,
                ReadAtUtc = x.ReadAtUtc,
                RelatedEventId = x.RelatedEventId,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new MarketNotFoundException($"Notification (ID={request.Id}) was not found.");

        return dto;
    }
}