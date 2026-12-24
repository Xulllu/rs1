using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.TicketTypes.Commands.Create;

public sealed class CreateTicketTypeCommandValidator : AbstractValidator<CreateTicketTypeCommand>
{
    public CreateTicketTypeCommandValidator()
    {
        RuleFor(x => x.EventPublicId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(TicketTypeEntity.Constraints.NameMaxLength);

        RuleFor(x => x.Description)
            .MaximumLength(TicketTypeEntity.Constraints.DescriptionMaxLength);

        RuleFor(x => x.PriceInBam)
            .GreaterThan(0);

        RuleFor(x => x.TotalQuantity)
            .GreaterThan(0)
            .LessThanOrEqualTo(100_000);

        RuleFor(x => x.MaxPerOrder)
            .GreaterThan(0)
            .LessThanOrEqualTo(100);

        RuleFor(x => x.SaleEndUtc)
            .GreaterThan(x => x.SaleStartUtc)
            .When(x => x.SaleStartUtc.HasValue && x.SaleEndUtc.HasValue)
            .WithMessage("SaleEndUtc must be after SaleStartUtc.");
    }
}