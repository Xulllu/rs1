namespace Market.Application.Modules.Events.EventCategories.Commands.Create;

public sealed class CreateEventCategoryCommand : IRequest<Guid>
{
    public required string Name { get; init; }
    public string? Slug { get; init; }
    public string? IconName { get; init; }
    public bool IsEnabled { get; init; } = true;
}