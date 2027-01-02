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

    [HttpGet("{publicId:guid}")]
    [AllowAnonymous]
    public async Task<GetEventCategoryByIdQueryDto> GetById(Guid publicId, CancellationToken ct)
    {
        return await sender.Send(new GetEventCategoryByIdQuery { PublicId = publicId }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<Guid>> Create(CreateEventCategoryCommand command, CancellationToken ct)
    {
        Guid publicId = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { publicId }, new { publicId });
    }

    [HttpPut("{publicId:guid}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(Guid publicId, UpdateEventCategoryCommand command, CancellationToken ct)
    {
        command.PublicId = publicId;
        await sender.Send(command, ct);
    }

    [HttpDelete("{publicId:guid}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(Guid publicId, CancellationToken ct)
    {
        await sender.Send(new DeleteEventCategoryCommand { PublicId = publicId }, ct);
    }
}