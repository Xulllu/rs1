using Market.Application.Modules.Events.Tags.Commands.Create;
using Market.Application.Modules.Events.Tags.Commands.Delete;
using Market.Application.Modules.Events.Tags.Commands.Update;
using Market.Application.Modules.Events.Tags.Queries.GetById;
using Market.Application.Modules.Events.Tags.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class TagsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListTagsQueryDto>> List([FromQuery] ListTagsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<GetTagByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetTagByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<int>> Create(CreateTagCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(int id, UpdateTagCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteTagCommand { Id = id }, ct);
    }
}