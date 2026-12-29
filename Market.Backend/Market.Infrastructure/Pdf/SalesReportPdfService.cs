using Market.Application.Abstractions;
using Market.Application.Modules.Ticketing.Orders.Queries.GetSalesReport;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Market.Infrastructure.Pdf;

public sealed class SalesReportPdfService : ISalesReportPdfService
{
    public byte[] Generate(GetEventSalesReportQueryDto dto)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header()
                    .Text("QuickTick — Event Sales Report")
                    .SemiBold().FontSize(18).FontColor(Colors.Blue.Medium);

                page.Content().Column(column =>
                {
                    column.Item().Text($"Event: {dto.EventTitle} ({dto.EventSlug})");
                    column.Item().Text($"Date range: {(dto.FromUtc?.ToString("dd.MM.yyyy") ?? "all")} to {(dto.ToUtc?.ToString("dd.MM.yyyy") ?? "all")}");
                    column.Item().Text($"Generated: {DateTime.UtcNow:dd.MM.yyyy HH:mm} UTC");

                    column.Item().PaddingTop(10).Text("Summary").SemiBold().FontSize(12);
                    column.Item().Text($"Total orders: {dto.TotalOrders}");
                    column.Item().Text($"Total tickets sold: {dto.TotalTicketsSold}");
                    column.Item().Text($"Total revenue: {dto.TotalRevenueInBam:F2} BAM");

                    column.Item().PaddingTop(10).Text("By Ticket Type").SemiBold().FontSize(12);
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Ticket Type").SemiBold();
                            header.Cell().Text("Qty Sold").SemiBold().AlignRight();
                            header.Cell().Text("Revenue").SemiBold().AlignRight();
                        });

                        foreach (var tt in dto.TicketTypes)
                        {
                            table.Cell().Text(tt.TicketTypeName);
                            table.Cell().Text(tt.QuantitySold.ToString()).AlignRight();
                            table.Cell().Text($"{tt.RevenueInBam:F2} BAM").AlignRight();
                        }
                    });

                    column.Item().PaddingTop(10).Text("Orders").SemiBold().FontSize(12);
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Order #").SemiBold();
                            header.Cell().Text("Buyer").SemiBold();
                            header.Cell().Text("Status").SemiBold();
                            header.Cell().Text("Date").SemiBold().AlignRight();
                            header.Cell().Text("Total").SemiBold().AlignRight();
                        });

                        foreach (var order in dto.Orders)
                        {
                            table.Cell().Text(order.OrderNumber);
                            table.Cell().Text(order.BuyerEmail);
                            table.Cell().Text(order.Status);
                            table.Cell().Text(order.CreatedAtUtc.ToString("dd.MM.yyyy HH:mm")).AlignRight();
                            table.Cell().Text($"{order.TotalInBam:F2} BAM").AlignRight();
                        }
                    });
                });

                page.Footer()
                    .AlignCenter()
                    .Text("QuickTick Event Sales Report").FontSize(8);
            });
        });

        return document.GeneratePdf();
    }
}