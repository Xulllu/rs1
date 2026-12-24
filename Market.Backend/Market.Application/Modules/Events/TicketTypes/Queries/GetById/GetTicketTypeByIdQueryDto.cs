namespace Market.Application.Modules.Events.TicketTypes.Queries.GetById;

public sealed class GetTicketTypeByIdQueryDto
{
    public required Guid PublicId { get; init; }
    public required Guid EventPublicId { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required decimal PriceInBam { get; init; }
    public required int TotalQuantity { get; init; }
    public required int SoldQuantity { get; init; }
    public required int AvailableQuantity { get; init; }
    public required int MaxPerOrder { get; init; }
    public DateTime? SaleStartUtc { get; init; }
    public DateTime? SaleEndUtc { get; init; }
    public required bool IsActive { get; init; }
}