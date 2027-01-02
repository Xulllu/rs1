namespace Market.Application.Modules.Finance.ExchangeRates.Commands.Delete;

public sealed class DeleteExchangeRateCommand : IRequest<Unit>
{
    public required Guid PublicId { get; set; }
}
