namespace Market.Application.Modules.Events.TicketTypes.Queries.List;

public sealed class ListTicketTypesQuery : BasePagedQuery<ListTicketTypesQueryDto>
{
    public Guid? EventPublicId { get; init; }
    public bool? IsActive { get; init; }
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
}