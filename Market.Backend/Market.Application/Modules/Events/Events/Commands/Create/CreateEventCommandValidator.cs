using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Events.Commands.Create;

public sealed class CreateEventCommandValidator : AbstractValidator<CreateEventCommand>
{
    public CreateEventCommandValidator()
    {
        RuleFor(x => x.CategoryPublicId)
            .NotEqual(Guid.Empty);

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(EventEntity.Constraints.TitleMaxLength);

        RuleFor(x => x.Slug)
            .MaximumLength(EventEntity.Constraints.SlugMaxLength)
            .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .WithMessage("Slug must contain only lowercase letters, numbers, and hyphens.")
            .When(x => !string.IsNullOrWhiteSpace(x.Slug));

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(EventEntity.Constraints.DescriptionMaxLength);

        RuleFor(x => x.EndUtc)
            .GreaterThan(x => x.StartUtc)
            .WithMessage("EndUtc must be after StartUtc.");

        RuleFor(x => x.Status)
            .IsInEnum();

        When(x => x.IsOnline, () =>
        {
            RuleFor(x => x.VenuePublicId)
                .Null()
                .WithMessage("Online events cannot specify a physical VenuePublicId.");

            RuleFor(x => x.OnlineMeetingUrl)
                .NotEmpty()
                .MaximumLength(EventEntity.Constraints.OnlineMeetingUrlMaxLength)
                .Must(UrlRules.IsAbsoluteHttpUrl)
                .WithMessage("OnlineMeetingUrl must be a valid http:// or https:// URL.");
        });

        When(x => !x.IsOnline, () =>
        {
            RuleFor(x => x.VenuePublicId)
                .NotNull()
                .WithMessage("Physical events require a VenuePublicId.");

            RuleFor(x => x.OnlineMeetingUrl)
                .Must(string.IsNullOrWhiteSpace)
                .WithMessage("Physical events cannot specify an OnlineMeetingUrl.");
        });
    }
}