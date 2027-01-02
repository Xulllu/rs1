using Market.Application.Modules.Geography.Cities.Commands.Create;
using Market.Application.Modules.Geography.Cities.Commands.Delete;
using Market.Application.Modules.Geography.Cities.Commands.Update;
using Market.Application.Modules.Geography.Cities.Queries.GetById;
using Market.Application.Modules.Geography.Cities.Queries.List;
using Market.Shared.Constants;
using Market.Application.Modules.Geography.Cities.Queries.Lookup;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class CitiesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListCitiesQueryDto>> List([FromQuery] ListCitiesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("lookup")]
    [AllowAnonymous]
    public async Task<List<LookupCitiesQueryDto>> Lookup([FromQuery] LookupCitiesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{publicId:guid}")]
    [AllowAnonymous]
    public async Task<GetCityByIdQueryDto> GetById(Guid publicId, CancellationToken ct)
    {
        return await sender.Send(new GetCityByIdQuery { PublicId = publicId }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<Guid>> Create(CreateCityCommand command, CancellationToken ct)
    {
        Guid publicId = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { publicId }, new { publicId });
    }

    [HttpPut("{publicId:guid}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(Guid publicId, UpdateCityCommand command, CancellationToken ct)
    {
        command.PublicId = publicId;
        await sender.Send(command, ct);
    }

    [HttpDelete("{publicId:guid}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(Guid publicId, CancellationToken ct)
    {
        await sender.Send(new DeleteCityCommand { PublicId = publicId }, ct);
    }
}