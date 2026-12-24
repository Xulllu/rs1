namespace Market.Application.Modules.Events.TicketTypes.Queries.GetById;

public sealed class GetTicketTypeByIdQuery : IRequest<GetTicketTypeByIdQueryDto>
{
    public required Guid PublicId { get; init; }
}