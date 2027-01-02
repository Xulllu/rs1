using Market.Application.Modules.Ticketing.Orders.Commands.Cancel;
using Market.Application.Modules.Ticketing.Orders.Commands.Refund;
using Market.Application.Modules.Ticketing.Orders.Queries.List;
using Market.Application.Modules.Ticketing.Orders.Queries.GetReceipt;
using Market.Application.Modules.Ticketing.Orders.Queries.GetSalesReport;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController(ISender sender) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<PageResult<ListOrdersQueryDto>> List([FromQuery] ListOrdersQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPost("{publicId:guid}/cancel")]
    [Authorize]
    public async Task Cancel(Guid publicId, CancellationToken ct)
    {
        await sender.Send(new CancelOrderCommand { OrderPublicId = publicId }, ct);
    }

    [HttpPost("{publicId:guid}/refund")]
    [Authorize]
    public async Task Refund(Guid publicId, CancellationToken ct)
    {
        await sender.Send(new RefundOrderCommand { OrderPublicId = publicId }, ct);
    }

    [HttpGet("{publicId:guid}/receipt")]
    [Authorize]
    public async Task<IActionResult> Receipt(Guid publicId, CancellationToken ct)
    {
        var result = await sender.Send(new GetOrderReceiptQuery { OrderPublicId = publicId }, ct);
        return File(result.PdfBytes, "application/pdf", result.FileName);
    }

    [HttpGet("{eventPublicId:guid}/sales-report")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<IActionResult> SalesReport(Guid eventPublicId, [FromQuery] DateTime? fromUtc, [FromQuery] DateTime? toUtc, CancellationToken ct)
    {
        var result = await sender.Send(new GetEventSalesReportQuery { EventPublicId = eventPublicId, FromUtc = fromUtc, ToUtc = toUtc }, ct);
        return File(result.PdfBytes, "application/pdf", result.FileName);
    }
}