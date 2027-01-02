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

    [HttpGet("{publicId:guid}")]
    [AllowAnonymous]
    public async Task<GetTagByIdQueryDto> GetById(Guid publicId, CancellationToken ct)
    {
        return await sender.Send(new GetTagByIdQuery { PublicId = publicId }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<Guid>> Create(CreateTagCommand command, CancellationToken ct)
    {
        Guid publicId = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { publicId }, new { publicId });
    }

    [HttpPut("{publicId:guid}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Update(Guid publicId, UpdateTagCommand command, CancellationToken ct)
    {
        command.PublicId = publicId;
        await sender.Send(command, ct);
    }

    [HttpDelete("{publicId:guid}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(Guid publicId, CancellationToken ct)
    {
        await sender.Send(new DeleteTagCommand { PublicId = publicId }, ct);
    }
}