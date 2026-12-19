using Market.Domain.Common;

namespace Market.Domain.Entities.System;

public sealed class AppSettingEntity : BaseEntity
{
    public int RefundDeadlineHoursBeforeEvent { get; set; } = 24;
    public int ReminderLeadTimeHours { get; set; } = 24;
    public int MaxTicketsPerOrder { get; set; } = 10;
    public decimal PlatformFeePercent { get; set; } = 3.00m;
}