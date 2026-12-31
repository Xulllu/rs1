using Market.Application.Modules.System.Analytics.Queries.JobLogs;
using Market.Application.Modules.System.Analytics.Queries.RevenueByCategory;
using Market.Application.Modules.System.Analytics.Queries.RevenueByCurrency;
using Market.Application.Modules.System.Analytics.Queries.TicketSales;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class AnalyticsController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Ticket sales summary (organizer/admin). Optional filters: fromUtc, toUtc, eventId.
    /// </summary>
    [HttpGet("ticket-sales")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<GetTicketSalesQueryDto> TicketSales([FromQuery] GetTicketSalesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// Revenue grouped by currency (organizer/admin). Optional filters: fromUtc, toUtc.
    /// </summary>
    [HttpGet("revenue-by-currency")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<GetRevenueByCurrencyQueryDto> RevenueByCurrency([FromQuery] GetRevenueByCurrencyQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// Revenue grouped by event category (organizer/admin). Optional filters: fromUtc, toUtc.
    /// </summary>
    [HttpGet("revenue-by-category")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<GetRevenueByCategoryQueryDto> RevenueByCategory([FromQuery] GetRevenueByCategoryQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// Background job logs (admin only). Paged, filterable by job name and success status.
    /// </summary>
    [HttpGet("job-logs")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<PageResult<GetJobLogsQueryDto>> JobLogs([FromQuery] GetJobLogsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}