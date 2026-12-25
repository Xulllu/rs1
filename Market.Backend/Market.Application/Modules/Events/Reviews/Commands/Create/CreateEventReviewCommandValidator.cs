using Market.Domain.Entities.Events;

namespace Market.Application.Modules.Events.Reviews.Commands.Create;

public sealed class CreateEventReviewCommandValidator : AbstractValidator<CreateEventReviewCommand>
{
    public CreateEventReviewCommandValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(EventReviewEntity.Constraints.MinRating, EventReviewEntity.Constraints.MaxRating)
            .WithMessage($"Rating must be between {EventReviewEntity.Constraints.MinRating} and {EventReviewEntity.Constraints.MaxRating}.");

        RuleFor(x => x.Comment)
            .MaximumLength(EventReviewEntity.Constraints.CommentMaxLength);
    }
}