namespace Market.Application.Modules.Ticketing.Orders.Commands.Refund;

public sealed class RefundOrderCommandValidator : AbstractValidator<RefundOrderCommand>
{
    public RefundOrderCommandValidator()
    {
        RuleFor(x => x.OrderPublicId)
            .NotEmpty();
    }
}