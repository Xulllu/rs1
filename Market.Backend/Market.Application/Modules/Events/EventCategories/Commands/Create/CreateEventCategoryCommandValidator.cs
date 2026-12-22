using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.EventCategories.Commands.Create;

public sealed class CreateEventCategoryCommandValidator : AbstractValidator<CreateEventCategoryCommand>
{
    public CreateEventCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(EventCategoryEntity.Constraints.NameMaxLength);

        //(?:-[a-z0-9]+)* — Followed by zero or more groups made of a single hyphen (-) plus at least one lowercase letter or digit
        //(?: just groups it without saving a separate regex capture).
        RuleFor(x => x.Slug)
            .MaximumLength(EventCategoryEntity.Constraints.SlugMaxLength)
            .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .WithMessage("Slug must contain only lowercase letters, numbers, and hyphens (e.g. live-music).")
            .When(x => !string.IsNullOrWhiteSpace(x.Slug));

        RuleFor(x => x.IconName)
            .MaximumLength(EventCategoryEntity.Constraints.IconNameMaxLength);
    }
}