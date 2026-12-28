namespace Market.Application.Modules.Ticketing.Orders.Commands.Cancel;

public sealed class CancelOrderCommandValidator : AbstractValidator<CancelOrderCommand>
{
    public CancelOrderCommandValidator()
    {
        RuleFor(x => x.OrderPublicId)
            .NotEmpty();
    }
}