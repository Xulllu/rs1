namespace Market.Application.Modules.Events.TicketTypes.Commands.Update;

public sealed class UpdateTicketTypeCommand : IRequest<Unit>
{
    [JsonIgnore]
    public Guid PublicId { get; set; }

    public required string Name { get; init; }
    public string? Description { get; init; }
    public required decimal PriceInBam { get; init; }
    public required int TotalQuantity { get; init; }
    public required int MaxPerOrder { get; init; }
    public DateTime? SaleStartUtc { get; init; }
    public DateTime? SaleEndUtc { get; init; }
    public bool IsActive { get; init; } = true;

    /// <summary>
    /// RowVersion value from the client (base64-encoded) for optimistic concurrency.
    /// </summary>
    public string? RowVersion { get; init; }
}