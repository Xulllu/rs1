using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Tags.Commands.Update;

public sealed class UpdateTagCommandValidator : AbstractValidator<UpdateTagCommand>
{
    public UpdateTagCommandValidator()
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