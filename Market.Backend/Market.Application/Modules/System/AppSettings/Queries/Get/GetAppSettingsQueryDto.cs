namespace Market.Application.Modules.System.AppSettings.Queries.Get;

public sealed class GetAppSettingsQueryDto
{
    public int RefundDeadlineHoursBeforeEvent { get; init; }
    public int ReminderLeadTimeHours { get; init; }
    public int MaxTicketsPerOrder { get; init; }
    public decimal PlatformFeePercent { get; init; }
    public DateTime? ModifiedAtUtc { get; init; }
}