using Market.Application.Modules.Ticketing.Orders.Queries.GetSalesReport;

namespace Market.Application.Abstractions;

public interface ISalesReportPdfService
{
    byte[] Generate(GetEventSalesReportQueryDto dto);
}