namespace Market.Application.Modules.System.Notifications.Queries.GetById;

public sealed class GetNotificationByIdQuery : IRequest<GetNotificationByIdQueryDto>
{
    public required int Id { get; init; }
}