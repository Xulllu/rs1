using Market.Domain.Entities.System;

namespace Market.Application.Modules.System.Notifications.Commands.Create;

public sealed class CreateNotificationCommandValidator : AbstractValidator<CreateNotificationCommand>
{
    public CreateNotificationCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0);

        RuleFor(x => x.RelatedEventPublicId)
            .NotEmpty().When(x => x.RelatedEventPublicId.HasValue)
            .WithMessage("RelatedEventPublicId must be a valid GUID when provided.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(NotificationEntity.Constraints.TitleMaxLength);

        RuleFor(x => x.Message)
            .NotEmpty()
            .MaximumLength(NotificationEntity.Constraints.MessageMaxLength);
    }
}