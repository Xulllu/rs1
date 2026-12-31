namespace Market.Application.Modules.System.Analytics.Queries.JobLogs;

public sealed class GetJobLogsQueryDto
{
    public required int Id { get; init; }
    public required string JobName { get; init; }
    public required DateTime StartedAtUtc { get; init; }
    public DateTime? FinishedAtUtc { get; init; }
    public required bool IsSuccess { get; init; }
    public required int ProcessedCount { get; init; }
    public string? Details { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}