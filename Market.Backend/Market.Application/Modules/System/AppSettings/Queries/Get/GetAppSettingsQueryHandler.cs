namespace Market.Application.Modules.System.AppSettings.Queries.Get;

public sealed class GetAppSettingsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetAppSettingsQuery, GetAppSettingsQueryDto>
{
    public async Task<GetAppSettingsQueryDto> Handle(GetAppSettingsQuery request, CancellationToken ct)
    {
        var settings = await ctx.AppSettings
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new GetAppSettingsQueryDto
            {
                RefundDeadlineHoursBeforeEvent = x.RefundDeadlineHoursBeforeEvent,
                ReminderLeadTimeHours = x.ReminderLeadTimeHours,
                MaxTicketsPerOrder = x.MaxTicketsPerOrder,
                PlatformFeePercent = x.PlatformFeePercent,
                ModifiedAtUtc = x.ModifiedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (settings is null)
            throw new MarketNotFoundException("Sistemske postavke nisu pronađene.");

        return settings;
    }
}