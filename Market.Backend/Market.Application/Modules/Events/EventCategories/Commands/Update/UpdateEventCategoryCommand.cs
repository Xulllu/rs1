namespace Market.Application.Modules.Events.EventCategories.Commands.Update;

public sealed class UpdateEventCategoryCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }

    public required string Name { get; init; }
    public string? Slug { get; init; }
    public string? IconName { get; init; }
    public bool IsEnabled { get; init; } = true;
}