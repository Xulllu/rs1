using Market.Application.Modules.Events.TicketTypes.Commands.Create;
using Market.Application.Modules.Events.TicketTypes.Commands.Delete;
using Market.Application.Modules.Events.TicketTypes.Commands.Update;
using Market.Application.Modules.Events.TicketTypes.Queries.GetById;
using Market.Application.Modules.Events.TicketTypes.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class TicketTypesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListTicketTypesQueryDto>> List([FromQuery] ListTicketTypesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{publicId:guid}")]
    [AllowAnonymous]
    public async Task<GetTicketTypeByIdQueryDto> GetById(Guid publicId, CancellationToken ct)
    {
        return await sender.Send(new GetTicketTypeByIdQuery { PublicId = publicId }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<Guid>> Create(CreateTicketTypeCommand command, CancellationToken ct)
    {
        Guid publicId = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { publicId }, new { publicId });
    }

    [HttpPut("{publicId:guid}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(Guid publicId, UpdateTicketTypeCommand command, CancellationToken ct)
    {
        command.PublicId = publicId;
        await sender.Send(command, ct);
    }

    [HttpDelete("{publicId:guid}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(Guid publicId, CancellationToken ct)
    {
        await sender.Send(new DeleteTicketTypeCommand { PublicId = publicId }, ct);
    }
}
