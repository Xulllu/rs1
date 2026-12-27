namespace Market.Application.Modules.Checkout.Commands.Create;

public sealed class CreateCheckoutCommandValidator : AbstractValidator<CreateCheckoutCommand>
{
    public CreateCheckoutCommandValidator()
    {
        RuleFor(x => x.Lines)
            .NotEmpty()
            .WithMessage("At least one ticket line is required.");

        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .LessThanOrEqualTo(10)
                .WithMessage("Quantity must be between 1 and 10.");

            line.RuleFor(x => x.Attendees)
                .NotEmpty()
                .WithMessage("At least one attendee is required per ticket line.");

            line.RuleForEach(x => x.Attendees).ChildRules(attendee =>
            {
                attendee.RuleFor(x => x.Name)
                    .NotEmpty()
                    .MaximumLength(150);
                attendee.RuleFor(x => x.Email)
                    .NotEmpty()
                    .EmailAddress()
                    .MaximumLength(200);
            });
        });

        RuleFor(x => x.CurrencyCode)
            .NotEmpty()
            .Length(3)
            .Matches("^[A-Za-z]{3}$")
            .WithMessage("CurrencyCode must be a 3-letter ISO code (e.g. BAM, EUR).");
    }
}