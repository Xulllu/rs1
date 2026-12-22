using Market.Application.Modules.Events.EventCategories.Commands.Create;
using Market.Application.Modules.Events.EventCategories.Commands.Delete;
using Market.Application.Modules.Events.EventCategories.Commands.Update;
using Market.Application.Modules.Events.EventCategories.Queries.GetById;
using Market.Application.Modules.Events.EventCategories.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class EventCategoriesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListEventCategoriesQueryDto>> List([FromQuery] ListEventCategoriesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<GetEventCategoryByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetEventCategoryByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<int>> Create(CreateEventCategoryCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(int id, UpdateEventCategoryCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteEventCategoryCommand { Id = id }, ct);
    }
}