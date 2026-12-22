namespace Market.Application.Modules.Events.EventCategories.Commands.Delete;

public sealed class DeleteEventCategoryCommand : IRequest<Unit>
{
    public required int Id { get; init; }
}