using Market.Domain.Entities.System;

namespace Market.Application.Modules.System.Analytics.Queries.JobLogs;

public sealed class GetJobLogsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetJobLogsQuery, PageResult<GetJobLogsQueryDto>>
{
    public async Task<PageResult<GetJobLogsQueryDto>> Handle(GetJobLogsQuery request, CancellationToken ct)
    {
        if (!currentUser.IsAdmin)
            throw new MarketForbiddenException("Only admins can view job logs.");

        IQueryable<BackgroundJobLogEntity> q = ctx.BackgroundJobLogs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.JobName))
        {
            var name = request.JobName.Trim();
            q = q.Where(x => x.JobName.Contains(name));
        }

        if (request.IsSuccess is not null)
        {
            q = q.Where(x => x.IsSuccess == request.IsSuccess.Value);
        }

        bool desc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        q = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "jobname" => desc
                ? q.OrderByDescending(x => x.JobName).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.JobName).ThenBy(x => x.Id),
            "issuccess" => desc
                ? q.OrderByDescending(x => x.IsSuccess).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.IsSuccess).ThenBy(x => x.Id),
            "processedcount" => desc
                ? q.OrderByDescending(x => x.ProcessedCount).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.ProcessedCount).ThenBy(x => x.Id),
            _ => desc
                ? q.OrderByDescending(x => x.StartedAtUtc).ThenByDescending(x => x.Id)
                : q.OrderBy(x => x.StartedAtUtc).ThenBy(x => x.Id)
        };

        var projected = q.Select(x => new GetJobLogsQueryDto
        {
            Id = x.Id,
            JobName = x.JobName,
            StartedAtUtc = x.StartedAtUtc,
            FinishedAtUtc = x.FinishedAtUtc,
            IsSuccess = x.IsSuccess,
            ProcessedCount = x.ProcessedCount,
            Details = x.Details,
            CreatedAtUtc = x.CreatedAtUtc
        });

        return await PageResult<GetJobLogsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}