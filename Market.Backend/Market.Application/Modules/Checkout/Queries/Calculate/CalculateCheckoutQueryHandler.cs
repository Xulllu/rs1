using Market.Domain.Entities.Events;
using Market.Domain.Enums;

namespace Market.Application.Modules.Checkout.Queries.Calculate;

public sealed class CalculateCheckoutQueryHandler(
    IAppDbContext ctx,
    ICurrencyConverter currencyConverter,
    IAppCurrentUser currentUser) : IRequestHandler<CalculateCheckoutQuery, CalculateCheckoutQueryDto>
{
    public async Task<CalculateCheckoutQueryDto> Handle(CalculateCheckoutQuery request, CancellationToken ct)
    {
        if (request.Lines.Count == 0)
            throw new MarketBusinessRuleException("checkout.emptyLines", "At least one ticket line is required.");

        var appSettings = await ctx.AppSettings
            .FirstOrDefaultAsync(ct);

        if (appSettings is null)
            throw new MarketNotFoundException("App settings are not configured.");

        var platformFeePercent = appSettings.PlatformFeePercent;

        var lines = new List<CheckoutLineDto>();
        decimal subtotalInBam = 0;

        foreach (var lineRequest in request.Lines)
        {
            var ticketType = await ctx.TicketTypes
                .AsNoTracking()
                .Include(x => x.Event)
                .FirstOrDefaultAsync(x => x.PublicId == lineRequest.TicketTypePublicId, ct);

            if (ticketType is null)
                throw new MarketNotFoundException($"Ticket type (PublicId={lineRequest.TicketTypePublicId}) was not found.");

            if (!ticketType.IsActive)
                throw new MarketBusinessRuleException("ticketType.inactive", $"Ticket type '{ticketType.Name}' is not active.");

            if (ticketType.Event.Status != EventStatusType.Published)
                throw new MarketBusinessRuleException("event.notPublished", $"Event '{ticketType.Event.Title}' is not published.");

            if (lineRequest.Quantity < 1 || lineRequest.Quantity > ticketType.MaxPerOrder)
                throw new MarketBusinessRuleException("checkout.invalidQuantity",
                    $"Quantity for '{ticketType.Name}' must be between 1 and {ticketType.MaxPerOrder}.");

            var available = ticketType.TotalQuantity - ticketType.SoldQuantity;
            if (lineRequest.Quantity > available)
                throw new MarketBusinessRuleException("checkout.notEnoughTickets",
                    $"Only {available} ticket(s) available for '{ticketType.Name}'.");

            var lineTotal = ticketType.PriceInBam * lineRequest.Quantity;
            subtotalInBam += lineTotal;

            lines.Add(new CheckoutLineDto
            {
                TicketTypePublicId = ticketType.PublicId,
                TicketTypeName = ticketType.Name,
                Quantity = lineRequest.Quantity,
                UnitPriceInBam = ticketType.PriceInBam,
                LineTotalInBam = lineTotal
            });
        }

        var platformFeeInBam = Math.Round(subtotalInBam * platformFeePercent / 100m, 2, MidpointRounding.AwayFromZero);
        var totalInBam = subtotalInBam + platformFeeInBam;

        var conversion = await currencyConverter.ConvertAsync(
            totalInBam,
            "BAM",
            request.CurrencyCode,
            ct: ct);

        return new CalculateCheckoutQueryDto
        {
            Lines = lines,
            SubtotalInBam = subtotalInBam,
            PlatformFeePercent = platformFeePercent,
            PlatformFeeInBam = platformFeeInBam,
            TotalInBam = totalInBam,
            CurrencyCode = conversion.To,
            AppliedExchangeRate = conversion.Rate,
            TotalInCurrency = conversion.ConvertedAmount,
            RateDateUtc = conversion.RateDateUtc
        };
    }
}