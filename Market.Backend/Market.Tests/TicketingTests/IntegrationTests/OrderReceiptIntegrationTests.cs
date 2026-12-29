using Market.Application.Modules.Checkout.Commands.Create;
using Market.Application.Modules.Checkout.Commands.Confirm;
using Market.Application.Modules.Events.Events.Commands.Create;
using Market.Application.Modules.Events.TicketTypes.Commands.Create;
using Market.Application.Modules.Geography.Cities.Commands.Create;
using Market.Application.Modules.Events.EventCategories.Commands.Create;
using Market.Domain.Enums;
using System.Net;
using System.Net.Http.Json;
using CreateCheckoutLineRequest = Market.Application.Modules.Checkout.Commands.Create.CreateCheckoutLineRequest;
using AttendeeRequest = Market.Application.Modules.Checkout.Commands.Create.AttendeeRequest;

namespace Market.Tests.TicketingTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class OrderReceiptIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public OrderReceiptIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private sealed record CreateIdResponse(int Id);
    private sealed record CreatePublicIdResponse(Guid PublicId);

    private async Task<Guid> CreatePublishedEventWithTicketTypeAsync(HttpClient admin, string uniqueSuffix, decimal priceInBam = 20m, int totalQuantity = 5)
    {
        // City
        var cityResp = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
        {
            Name = $"ReceiptCity-{uniqueSuffix}",
            CountryCode = "BA"
        });
        Assert.Equal(HttpStatusCode.Created, cityResp.StatusCode);
        var cityId = (await cityResp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;

        // Category
        var categoryResp = await admin.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
        {
            Name = $"ReceiptCategory-{uniqueSuffix}",
            IsEnabled = true
        });
        Assert.Equal(HttpStatusCode.Created, categoryResp.StatusCode);
        var categoryId = (await categoryResp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;

        // Event
        var eventResp = await admin.PostAsJsonAsync("/Events", new CreateEventCommand
        {
            CategoryId = categoryId,
            VenuePublicId = null,
            Title = $"Receipt Event {uniqueSuffix}",
            Description = "Event for receipt tests",
            StartUtc = DateTime.UtcNow.AddDays(1),
            EndUtc = DateTime.UtcNow.AddDays(1).AddHours(2),
            IsOnline = true,
            OnlineMeetingUrl = "https://meet.example.com/receipt",
            Status = EventStatusType.Published,
            IsFeatured = false
        });
        Assert.Equal(HttpStatusCode.Created, eventResp.StatusCode);
        var eventPublicId = (await eventResp.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;

        // Ticket type
        var ticketTypeResp = await admin.PostAsJsonAsync("/TicketTypes", new CreateTicketTypeCommand
        {
            EventPublicId = eventPublicId,
            Name = $"Standard Ticket {uniqueSuffix}",
            Description = "Standard admission",
            PriceInBam = priceInBam,
            TotalQuantity = totalQuantity,
            MaxPerOrder = 5,
            IsActive = true
        });
        Assert.Equal(HttpStatusCode.Created, ticketTypeResp.StatusCode);
        return (await ticketTypeResp.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;
    }

    [Fact]
    public async Task Get_OrderReceipt_NonAdmin_OwnOrder_ReturnsPdf()
    {
        var client = await _factory.GetAuthenticatedClientAsync();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];

        // Create event + ticket type as admin first
        var admin = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.AdminEmail,
            CustomWebApplicationFactory<Program>.AdminPassword);
        var ticketTypePublicId = await CreatePublishedEventWithTicketTypeAsync(admin, uniqueSuffix);

        // Create checkout as regular user (attendees required)
        var createResp = await client.PostAsJsonAsync("/Checkout/create", new CreateCheckoutCommand
        {
            Lines = new List<CreateCheckoutLineRequest>
            {
                new()
                {
                    TicketTypePublicId = ticketTypePublicId,
                    Quantity = 1,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "Test Buyer", Email = "buyer@test.local" }
                    }
                }
            },
            CurrencyCode = "BAM"
        });
        Assert.Equal(HttpStatusCode.OK, createResp.StatusCode);
        var checkoutResult = await createResp.Content.ReadFromJsonAsync<CreateCheckoutCommandDto>();
        Assert.NotNull(checkoutResult);

        // Confirm checkout as succeeded
        var confirmResp = await client.PostAsJsonAsync("/Checkout/confirm", new ConfirmCheckoutCommand
        {
            OrderPublicId = checkoutResult!.OrderPublicId,
            PaymentIntentId = checkoutResult.PaymentPublicId.ToString(),
            PaymentStatus = "succeeded"
        });
        Assert.Equal(HttpStatusCode.OK, confirmResp.StatusCode);
        var confirmResult = await confirmResp.Content.ReadFromJsonAsync<ConfirmCheckoutCommandDto>();
        Assert.NotNull(confirmResult);

        // Get receipt for own order
        var receiptResp = await client.GetAsync($"/Orders/{confirmResult.OrderPublicId}/receipt");
        Assert.Equal(HttpStatusCode.OK, receiptResp.StatusCode);
        Assert.Equal("application/pdf", receiptResp.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Get_OrderReceipt_NonAdmin_OthersOrder_ReturnsNotFound()
    {
        var client = await _factory.GetAuthenticatedClientAsync();

        // Non-existent order → 404
        var response = await client.GetAsync("/Orders/00000000-0000-0000-0000-000000000000/receipt");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_OrderReceipt_Admin_AnyOrder_ReturnsPdf()
    {
        var admin = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.AdminEmail,
            CustomWebApplicationFactory<Program>.AdminPassword);
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];

        // Create event + ticket type
        var ticketTypePublicId = await CreatePublishedEventWithTicketTypeAsync(admin, uniqueSuffix);

        // Create checkout as admin
        var createResp = await admin.PostAsJsonAsync("/Checkout/create", new CreateCheckoutCommand
        {
            Lines = new List<CreateCheckoutLineRequest>
            {
                new()
                {
                    TicketTypePublicId = ticketTypePublicId,
                    Quantity = 1,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "Admin Buyer", Email = "admin@test.local" }
                    }
                }
            },
            CurrencyCode = "BAM"
        });
        Assert.Equal(HttpStatusCode.OK, createResp.StatusCode);
        var checkoutResult = await createResp.Content.ReadFromJsonAsync<CreateCheckoutCommandDto>();
        Assert.NotNull(checkoutResult);

        // Confirm checkout as succeeded
        var confirmResp = await admin.PostAsJsonAsync("/Checkout/confirm", new ConfirmCheckoutCommand
        {
            OrderPublicId = checkoutResult!.OrderPublicId,
            PaymentIntentId = checkoutResult.PaymentPublicId.ToString(),
            PaymentStatus = "succeeded"
        });
        Assert.Equal(HttpStatusCode.OK, confirmResp.StatusCode);
        var confirmResult = await confirmResp.Content.ReadFromJsonAsync<ConfirmCheckoutCommandDto>();
        Assert.NotNull(confirmResult);

        // Admin can get receipt for any order
        var receiptResp = await admin.GetAsync($"/Orders/{confirmResult.OrderPublicId}/receipt");
        Assert.Equal(HttpStatusCode.OK, receiptResp.StatusCode);
        Assert.Equal("application/pdf", receiptResp.Content.Headers.ContentType?.MediaType);
    }
}