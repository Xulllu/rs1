namespace Market.Application.Modules.System.Analytics.Queries.RevenueByCategory;

public sealed class GetRevenueByCategoryQueryDto
{
    public required List<RevenueByCategoryItemDto> Items { get; init; } = [];
    public required decimal TotalRevenueInBam { get; init; }
}

public sealed class RevenueByCategoryItemDto
{
    public required int CategoryId { get; init; }
    public required string CategoryName { get; init; }
    public required string CategorySlug { get; init; }
    public required int OrderCount { get; init; }
    public required int TicketCount { get; init; }
    public required decimal RevenueInBam { get; init; }
}