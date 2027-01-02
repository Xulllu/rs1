using Market.Application.Modules.System.Notifications.Commands.Create;
using Market.Application.Modules.System.Notifications.Commands.Delete;
using Market.Application.Modules.System.Notifications.Commands.MarkAllRead;
using Market.Application.Modules.System.Notifications.Commands.MarkRead;
using Market.Application.Modules.System.Notifications.Queries.GetById;
using Market.Application.Modules.System.Notifications.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class NotificationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<PageResult<ListNotificationsQueryDto>> List(
        [FromQuery] ListNotificationsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{publicId:guid}")]
    [Authorize]
    public async Task<GetNotificationByIdQueryDto> GetById(Guid publicId, CancellationToken ct)
    {
        return await sender.Send(new GetNotificationByIdQuery { PublicId = publicId }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<Guid>> Create(CreateNotificationCommand command, CancellationToken ct)
    {
        Guid publicId = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { publicId }, new { publicId });
    }

    [HttpPost("{publicId:guid}/read")]
    [Authorize]
    public async Task MarkRead(Guid publicId, CancellationToken ct)
    {
        await sender.Send(new MarkNotificationReadCommand { PublicId = publicId }, ct);
    }

    [HttpPost("read-all")]
    [Authorize]
    public async Task<ActionResult<int>> MarkAllRead(CancellationToken ct)
    {
        int count = await sender.Send(new MarkAllNotificationsReadCommand(), ct);
        return Ok(count);
    }

    [HttpDelete("{publicId:guid}")]
    [Authorize]
    public async Task Delete(Guid publicId, CancellationToken ct)
    {
        await sender.Send(new DeleteNotificationCommand { PublicId = publicId }, ct);
    }
}