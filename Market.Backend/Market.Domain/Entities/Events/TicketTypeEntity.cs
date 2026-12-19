using System;
using System.Collections.Generic;
using System.Text;
using Market.Domain.Common;

namespace Market.Domain.Entities.Events;

public sealed class TicketTypeEntity : BaseEntity
{
    public Guid PublicId { get; set; } = Guid.NewGuid();

    public int EventId { get; set; }
    public EventEntity? Event { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PriceInBam { get; set; }

    public int TotalQuantity { get; set; }
    public int SoldQuantity { get; set; }
    public int MaxPerOrder { get; set; } = 10;

    public DateTime? SaleStartUtc { get; set; }
    public DateTime? SaleEndUtc { get; set; }
    public bool IsActive { get; set; } = true;

    public byte[] RowVersion { get; set; } = [];

    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int DescriptionMaxLength = 500;
    }
}