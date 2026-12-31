namespace Market.Application.Modules.System.Analytics.Queries.RevenueByCurrency;

public sealed class GetRevenueByCurrencyQueryDto
{
    public required List<RevenueByCurrencyItemDto> Items { get; init; } = [];
    public required decimal TotalRevenueInBam { get; init; }
}

public sealed class RevenueByCurrencyItemDto
{
    public required string CurrencyCode { get; init; }
    public required int OrderCount { get; init; }
    public required decimal TotalInCurrency { get; init; }
    public required decimal TotalInBam { get; init; }
}