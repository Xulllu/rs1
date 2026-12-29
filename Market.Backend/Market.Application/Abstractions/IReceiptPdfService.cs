using Market.Application.Modules.Ticketing.Orders.Queries.GetReceipt;

namespace Market.Application.Abstractions;

public interface IReceiptPdfService
{
    byte[] Generate(GetOrderReceiptQueryDto dto);
}