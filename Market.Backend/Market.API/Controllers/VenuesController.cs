using Market.Application.Modules.Geography.Venues.Commands.Create;
using Market.Application.Modules.Geography.Venues.Commands.Delete;
using Market.Application.Modules.Geography.Venues.Commands.Update;
using Market.Application.Modules.Geography.Venues.Queries.GetById;
using Market.Application.Modules.Geography.Venues.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class VenuesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListVenuesQueryDto>> List([FromQuery] ListVenuesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{publicId:guid}")]
    [AllowAnonymous]
    public async Task<GetVenueByIdQueryDto> GetById(Guid publicId, CancellationToken ct)
    {
        return await sender.Send(new GetVenueByIdQuery { PublicId = publicId }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<Guid>> Create(CreateVenueCommand command, CancellationToken ct)
    {
        Guid publicId = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { publicId }, new { publicId });
    }

    [HttpPut("{publicId:guid}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(Guid publicId, UpdateVenueCommand command, CancellationToken ct)
    {
        command.PublicId = publicId;
        await sender.Send(command, ct);
    }

    [HttpDelete("{publicId:guid}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(Guid publicId, CancellationToken ct)
    {
        await sender.Send(new DeleteVenueCommand { PublicId = publicId }, ct);
    }
}