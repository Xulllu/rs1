namespace Market.Application.Modules.System.Analytics.Queries.RevenueByCurrency;

public sealed class GetRevenueByCurrencyQuery : IRequest<GetRevenueByCurrencyQueryDto>
{
    public DateTime? FromUtc { get; init; }
    public DateTime? ToUtc { get; init; }
}