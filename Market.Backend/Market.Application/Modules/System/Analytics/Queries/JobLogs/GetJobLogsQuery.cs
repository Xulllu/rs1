namespace Market.Application.Modules.System.Analytics.Queries.JobLogs;

public sealed class GetJobLogsQuery : BasePagedQuery<GetJobLogsQueryDto>
{
    public string? JobName { get; init; }
    public bool? IsSuccess { get; init; }
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
}