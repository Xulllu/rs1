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

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<GetNotificationByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetNotificationByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<int>> Create(CreateNotificationCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPost("{id:int}/read")]
    [Authorize]
    public async Task MarkRead(int id, CancellationToken ct)
    {
        await sender.Send(new MarkNotificationReadCommand { Id = id }, ct);
    }

    [HttpPost("read-all")]
    [Authorize]
    public async Task<ActionResult<int>> MarkAllRead(CancellationToken ct)
    {
        int count = await sender.Send(new MarkAllNotificationsReadCommand(), ct);
        return Ok(count);
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteNotificationCommand { Id = id }, ct);
    }
}