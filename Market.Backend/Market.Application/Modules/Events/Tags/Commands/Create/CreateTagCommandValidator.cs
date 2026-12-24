using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Tags.Commands.Create;

public sealed class CreateTagCommandValidator : AbstractValidator<CreateTagCommand>
{
    public CreateTagCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(TagEntity.Constraints.NameMaxLength);

        RuleFor(x => x.Slug)
            .MaximumLength(TagEntity.Constraints.SlugMaxLength)
            .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .WithMessage("Slug must contain only lowercase letters, numbers, and hyphens (e.g. live-music).")
            .When(x => !string.IsNullOrWhiteSpace(x.Slug));
    }
}