using Market.Application.Modules.System.Notifications.Queries.GetById;

public sealed class GetNotificationByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetNotificationByIdQuery, GetNotificationByIdQueryDto>
{
    public async Task<GetNotificationByIdQueryDto> Handle(GetNotificationByIdQuery request, CancellationToken ct)
    {
        if (!currentUser.IsAuthenticated)
            throw new MarketUnauthorizedException("You must be logged in to view notifications.");

        var notification = await ctx.Notifications
            .AsNoTracking()
            .Include(x => x.RelatedEvent)
            .FirstOrDefaultAsync(x => x.PublicId == request.PublicId && x.UserId == currentUser.UserId!.Value, ct);

        if (notification is null)
            throw new MarketNotFoundException($"Notification (PublicId={request.PublicId}) was not found.");

        return new GetNotificationByIdQueryDto
        {
            Id = notification.Id,
            PublicId = notification.PublicId,
            Type = notification.Type,
            Title = notification.Title,
            Message = notification.Message,
            IsRead = notification.IsRead,
            ReadAtUtc = notification.ReadAtUtc,
            RelatedEventPublicId = notification.RelatedEvent?.PublicId,
            CreatedAtUtc = notification.CreatedAtUtc
        };
    }
}