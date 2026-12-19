using Market.Domain.Common;

namespace Market.Domain.Entities.System;

public sealed class BackgroundJobLogEntity : BaseEntity
{
    public string JobName { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public DateTime? FinishedAtUtc { get; set; }
    public bool IsSuccess { get; set; }
    public int ProcessedCount { get; set; }
    public string? Details { get; set; }

    public static class Constraints
    {
        public const int JobNameMaxLength = 100;
        public const int DetailsMaxLength = 1000;
    }
}