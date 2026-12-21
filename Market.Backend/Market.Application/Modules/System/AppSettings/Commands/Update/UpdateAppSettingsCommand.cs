namespace Market.Application.Modules.System.AppSettings.Commands.Update;

public sealed class UpdateAppSettingsCommand : IRequest
{
    public int RefundDeadlineHoursBeforeEvent { get; set; }
    public int ReminderLeadTimeHours { get; set; }
    public int MaxTicketsPerOrder { get; set; }
    public decimal PlatformFeePercent { get; set; }
}