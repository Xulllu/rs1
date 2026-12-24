namespace Market.Application.Modules.Events.TicketTypes.Commands.Create;

public sealed class CreateTicketTypeCommand : IRequest<Guid>
{
    public required Guid EventPublicId { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required decimal PriceInBam { get; init; }
    public required int TotalQuantity { get; init; }
    public required int MaxPerOrder { get; init; }
    public DateTime? SaleStartUtc { get; init; }
    public DateTime? SaleEndUtc { get; init; }
    public bool IsActive { get; init; } = true;
}