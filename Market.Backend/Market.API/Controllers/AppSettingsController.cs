using Market.Application.Modules.System.AppSettings.Commands.Update;
using Market.Application.Modules.System.AppSettings.Queries.Get;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class AppSettingsController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Returns current platform settings (refund deadline, reminder lead time, max tickets, platform fee).
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<GetAppSettingsQueryDto> Get(CancellationToken ct)
    {
        return await sender.Send(new GetAppSettingsQuery(), ct);
    }

    /// <summary>
    /// Updates platform settings (Admin only).
    /// </summary>
    [HttpPut]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(UpdateAppSettingsCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
        // EmptyResultToNoContentFilter returns 204 No Content
    }
}