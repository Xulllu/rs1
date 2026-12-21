namespace Market.Application.Modules.System.AppSettings.Commands.Update;

public sealed class UpdateAppSettingsCommandValidator : AbstractValidator<UpdateAppSettingsCommand>
{
    public UpdateAppSettingsCommandValidator()
    {
        //runs automatically in ValidationBehavior before the handler is executed.
        RuleFor(x => x.RefundDeadlineHoursBeforeEvent)
            .InclusiveBetween(0, 720)
            .WithMessage("Refund deadline must be between 0 and 720 hours.");

        RuleFor(x => x.ReminderLeadTimeHours)
            .InclusiveBetween(1, 168)
            .WithMessage("Reminder lead time must be between 1 and 168 hours.");

        RuleFor(x => x.MaxTicketsPerOrder)
            .InclusiveBetween(1, 50)
            .WithMessage("Maximum ticket count per order is between 1 and 50.");

        RuleFor(x => x.PlatformFeePercent)
            .InclusiveBetween(0m, 25m)
            .PrecisionScale(5, 2, ignoreTrailingZeros: true)
            .WithMessage("Platform fee must be between 0% and 25% (maximum 2 decimal places).");
    }
}