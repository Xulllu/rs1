namespace Market.Application.Modules.Events.EventCategories.Commands.Delete;

public sealed class DeleteEventCategoryCommand : IRequest<Unit>
{
    public required Guid PublicId { get; init; }
}