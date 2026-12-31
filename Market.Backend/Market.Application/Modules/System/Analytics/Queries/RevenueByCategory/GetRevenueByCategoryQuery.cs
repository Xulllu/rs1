namespace Market.Application.Modules.System.Analytics.Queries.RevenueByCategory;

public sealed class GetRevenueByCategoryQuery : IRequest<GetRevenueByCategoryQueryDto>
{
    public DateTime? FromUtc { get; init; }
    public DateTime? ToUtc { get; init; }
}