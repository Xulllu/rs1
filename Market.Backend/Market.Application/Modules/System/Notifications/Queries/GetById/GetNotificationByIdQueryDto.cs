using Market.Domain.Enums;

namespace Market.Application.Modules.System.Notifications.Queries.GetById;

public sealed class GetNotificationByIdQueryDto
{
    public required int Id { get; init; }
    public required Guid PublicId { get; init; }
    public required NotificationType Type { get; init; }
    public required string Title { get; init; }
    public required string Message { get; init; }
    public required bool IsRead { get; init; }
    public DateTime? ReadAtUtc { get; init; }
    public Guid? RelatedEventPublicId { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}