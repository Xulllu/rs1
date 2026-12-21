namespace Market.Application.Modules.System.AppSettings.Commands.Update;

public sealed class UpdateAppSettingsCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateAppSettingsCommand>
{
    public async Task Handle(UpdateAppSettingsCommand request, CancellationToken ct)
    {
        var settings = await ctx.AppSettings
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync(ct);

        if (settings is null)
            throw new MarketNotFoundException("Sistemske postavke nisu pronađene.");

        settings.RefundDeadlineHoursBeforeEvent = request.RefundDeadlineHoursBeforeEvent;
        settings.ReminderLeadTimeHours = request.ReminderLeadTimeHours;
        settings.MaxTicketsPerOrder = request.MaxTicketsPerOrder;
        settings.PlatformFeePercent = request.PlatformFeePercent;

        await ctx.SaveChangesAsync(ct);
    }
}