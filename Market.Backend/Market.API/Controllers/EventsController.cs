using Market.Application.Modules.Events.Events.Commands.Create;
using Market.Application.Modules.Events.Events.Commands.Delete;
using Market.Application.Modules.Events.Events.Commands.Update;
using Market.Application.Modules.Events.Events.Queries.GetById;
using Market.Application.Modules.Events.Events.Queries.List;
using Market.Application.Modules.Events.Banner.Commands.UploadBanner;
using Market.Application.Modules.Events.Banner.Commands.DeleteBanner;
using Microsoft.AspNetCore.Http;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class EventsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListEventsQueryDto>> List([FromQuery] ListEventsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{publicId:guid}")]
    [AllowAnonymous]
    public async Task<GetEventByIdQueryDto> GetById(Guid publicId, CancellationToken ct)
    {
        return await sender.Send(new GetEventByIdQuery { PublicId = publicId }, ct);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Guid>> Create(CreateEventCommand command, CancellationToken ct)
    {
        Guid publicId = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { publicId }, new { publicId });
    }

    [HttpPut("{publicId:guid}")]
    [Authorize]
    public async Task Update(Guid publicId, UpdateEventCommand command, CancellationToken ct)
    {
        command.PublicId = publicId;
        await sender.Send(command, ct);
    }

    [HttpDelete("{publicId:guid}")]
    [Authorize]
    public async Task Delete(Guid publicId, CancellationToken ct)
    {
        await sender.Send(new DeleteEventCommand { PublicId = publicId }, ct);
    }

    [HttpPost("{publicId:guid}/banner")]
    [Authorize]
    public async Task<ActionResult<string>> UploadBanner(Guid publicId, IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var url = await sender.Send(new UploadEventBannerCommand { PublicId = publicId, Content = stream }, ct);
        return Ok(new { url });
    }

    [HttpDelete("{publicId:guid}/banner")]
    [Authorize]
    public async Task DeleteBanner(Guid publicId, CancellationToken ct)
    {
        await sender.Send(new DeleteEventBannerCommand { PublicId = publicId }, ct);
    }
}