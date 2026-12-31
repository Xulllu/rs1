using Market.Application.Abstractions;
using Market.Application.Modules.Checkout.Commands.Create;
using Market.Application.Modules.Checkout.Commands.CreatePaymentIntent;
using Market.Application.Modules.Checkout.Queries.Calculate;
using Market.Shared.Constants;
using Market.Application.Modules.Checkout.Commands.Confirm;
using Microsoft.AspNetCore.RateLimiting;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[EnableRateLimiting("fixed")]
public class CheckoutController(ISender sender) : ControllerBase
{
    [HttpPost("calculate")]
    [Authorize]
    public async Task<CalculateCheckoutQueryDto> Calculate([FromBody] CalculateCheckoutQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPost("create")]
    [Authorize]
    public async Task<ActionResult<CreateCheckoutCommandDto>> Create([FromBody] CreateCheckoutCommand command, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Ok(result);
    }

    [HttpPost("payment-intent")]
    [Authorize]
    public async Task<ActionResult<PaymentIntentResult>> CreatePaymentIntent([FromBody] CreatePaymentIntentCommand command, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Ok(result);
    }

    [HttpPost("confirm")]
    [Authorize]
    public async Task<ActionResult<ConfirmCheckoutCommandDto>> Confirm([FromBody] ConfirmCheckoutCommand command, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);
        return Ok(result);
    }
}