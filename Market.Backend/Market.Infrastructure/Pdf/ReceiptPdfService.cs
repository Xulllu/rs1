using Market.Application.Abstractions;
using Market.Application.Modules.Ticketing.Orders.Queries.GetReceipt;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Market.Infrastructure.Pdf;

public sealed class ReceiptPdfService : IReceiptPdfService
{
    public byte[] Generate(GetOrderReceiptQueryDto dto)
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
                    .Text("QuickTick — Order Receipt")
                    .SemiBold().FontSize(18).FontColor(Colors.Blue.Medium);

                page.Content().Column(column =>
                {
                    column.Item().Text($"Order #{dto.OrderNumber}");
                    column.Item().Text($"Status: {dto.Status}");
                    column.Item().Text($"Date: {dto.CreatedAtUtc:dd.MM.yyyy HH:mm} UTC");
                    column.Item().Text($"Buyer: {dto.BuyerName} ({dto.BuyerEmail})");
                    column.Item().Text($"Currency: {dto.CurrencyCode}");

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Ticket Type").SemiBold();
                            header.Cell().Text("Qty").SemiBold().AlignRight();
                            header.Cell().Text("Unit Price").SemiBold().AlignRight();
                            header.Cell().Text("Total").SemiBold().AlignRight();
                        });

                        foreach (var item in dto.Items)
                        {
                            table.Cell().Text(item.TicketTypeName);
                            table.Cell().Text(item.Quantity.ToString()).AlignRight();
                            table.Cell().Text($"{item.UnitPriceInBam:F2} {dto.CurrencyCode}").AlignRight();
                            table.Cell().Text($"{item.LineTotalInBam:F2} {dto.CurrencyCode}").AlignRight();

                            foreach (var ticket in item.Tickets)
                            {
                                table.Cell().Text($"  Ticket: {ticket.TicketCode}");
                                table.Cell().Text("");
                                table.Cell().Text("");
                                table.Cell().Text("");
                            }
                        }
                    });

                    column.Item().PaddingTop(10).AlignRight().Text($"Grand Total: {dto.TotalInBam:F2} {dto.CurrencyCode}").SemiBold().FontSize(12);
                });

                page.Footer()
                    .AlignCenter()
                    .Text("QuickTick Order Receipt").FontSize(8);
            });
        });

        return document.GeneratePdf();
    }
}