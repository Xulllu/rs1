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

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<GetCityByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetCityByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<int>> Create(CreateCityCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(int id, UpdateCityCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteCityCommand { Id = id }, ct);
    }
}