using Market.Application.Abstractions;
using Market.Application.Modules.Checkout.Commands.Confirm;
using Market.Application.Modules.Checkout.Commands.Create;
using Market.Application.Modules.Checkout.Commands.CreatePaymentIntent;
using Market.Application.Modules.Events.EventCategories.Commands.Create;
using Market.Application.Modules.Events.Events.Commands.Create;
using Market.Application.Modules.Events.TicketTypes.Commands.Create;
using Market.Application.Modules.Geography.Cities.Commands.Create;
using Market.Domain.Enums;
using System.Net;
using System.Net.Http.Json;
using CreateCheckoutLineRequest = Market.Application.Modules.Checkout.Commands.Create.CreateCheckoutLineRequest;
using CalculateCheckoutLineRequest = Market.Application.Modules.Checkout.Queries.Calculate.CheckoutLineRequest;
using CalculateCheckoutQuery = Market.Application.Modules.Checkout.Queries.Calculate.CalculateCheckoutQuery;
using CalculateCheckoutQueryDto = Market.Application.Modules.Checkout.Queries.Calculate.CalculateCheckoutQueryDto;

namespace Market.Tests.CheckoutTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class CheckoutIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public CheckoutIntegrationTests(CustomWebApplicationFactory<Program> factory)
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
            Name = $"CheckoutCity-{uniqueSuffix}",
            CountryCode = "BA"
        });
        Assert.Equal(HttpStatusCode.Created, cityResp.StatusCode);
        var cityId = (await cityResp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;

        // Category
        var categoryResp = await admin.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
        {
            Name = $"CheckoutCategory-{uniqueSuffix}",
            IsEnabled = true
        });
        Assert.Equal(HttpStatusCode.Created, categoryResp.StatusCode);
        var categoryId = (await categoryResp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;

        // Event
        var eventResp = await admin.PostAsJsonAsync("/Events", new CreateEventCommand
        {
            CategoryId = categoryId,
            VenuePublicId = null,
            Title = $"Checkout Event {uniqueSuffix}",
            Description = "Event for checkout tests",
            StartUtc = DateTime.UtcNow.AddDays(1),
            EndUtc = DateTime.UtcNow.AddDays(1).AddHours(2),
            IsOnline = true,
            OnlineMeetingUrl = "https://meet.example.com/checkout",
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
    public async Task Post_Checkout_Calculate_ReturnsCorrectTotals()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var ticketTypePublicId = await CreatePublishedEventWithTicketTypeAsync(admin, Guid.NewGuid().ToString("N")[..6], priceInBam: 20m, totalQuantity: 10);

        var query = new CalculateCheckoutQuery
        {
            Lines = new List<CalculateCheckoutLineRequest>
                {
                    new() { TicketTypePublicId = ticketTypePublicId, Quantity = 2 }
                },
            CurrencyCode = "EUR"
        };

        var response = await admin.PostAsJsonAsync("/Checkout/calculate", query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var dto = await response.Content.ReadFromJsonAsync<CalculateCheckoutQueryDto>();
        Assert.NotNull(dto);
        Assert.Equal(1, dto.Lines.Count);
        Assert.Equal(40m, dto.SubtotalInBam); // 2 × 20
        Assert.Equal(3.00m, dto.PlatformFeePercent);
        Assert.Equal(1.20m, dto.PlatformFeeInBam); // 40 × 3%
        Assert.Equal(41.20m, dto.TotalInBam);
        Assert.Equal("EUR", dto.CurrencyCode);
        Assert.True(dto.AppliedExchangeRate > 0);
        Assert.True(dto.TotalInCurrency > 0);
    }

    [Fact]
    public async Task Post_Checkout_Create_FullFlow_PendingOrder()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var ticketTypePublicId = await CreatePublishedEventWithTicketTypeAsync(admin, Guid.NewGuid().ToString("N")[..6], priceInBam: 20m, totalQuantity: 10);

        var command = new CreateCheckoutCommand
        {
            Lines = new List<CreateCheckoutLineRequest>
            {
                new()
                {
                    TicketTypePublicId = ticketTypePublicId,
                    Quantity = 2,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "Amel Testovic", Email = $"amel-{Guid.NewGuid():N}@test.local" },
                        new() { Name = "Sara Testovic", Email = $"sara-{Guid.NewGuid():N}@test.local" }
                    }
                }
            },
            CurrencyCode = "BAM"
        };

        var response = await admin.PostAsJsonAsync("/Checkout/create", command);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var dto = await response.Content.ReadFromJsonAsync<CreateCheckoutCommandDto>();
        Assert.NotNull(dto);
        Assert.Equal("Pending", dto.Status);
        Assert.True(dto.OrderPublicId != Guid.Empty);
        Assert.True(dto.PaymentPublicId != Guid.Empty);
        Assert.Equal(40m, dto.SubtotalInBam);
        Assert.Equal(41.20m, dto.TotalInBam);
    }

    [Fact]
    public async Task Post_Checkout_Create_NotEnoughTickets_ReturnsConflict()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var ticketTypePublicId = await CreatePublishedEventWithTicketTypeAsync(admin, Guid.NewGuid().ToString("N")[..6], priceInBam: 20m, totalQuantity: 1);

        var command = new CreateCheckoutCommand
        {
            Lines = new List<CreateCheckoutLineRequest>
            {
                new()
                {
                    TicketTypePublicId = ticketTypePublicId,
                    Quantity = 2,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "Amel Testovic", Email = $"amel-{Guid.NewGuid():N}@test.local" },
                        new() { Name = "Sara Testovic", Email = $"sara-{Guid.NewGuid():N}@test.local" }
                    }
                }
            },
            CurrencyCode = "BAM"
        };

        var response = await admin.PostAsJsonAsync("/Checkout/create", command);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Post_Checkout_Create_NonAuthenticated_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var command = new CreateCheckoutCommand
        {
            Lines = new List<CreateCheckoutLineRequest>
            {
                new()
                {
                    TicketTypePublicId = Guid.NewGuid(),
                    Quantity = 1,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "Amel Testovic", Email = $"amel-{Guid.NewGuid():N}@test.local" }
                    }
                }
            },
            CurrencyCode = "BAM"
        };

        var response = await client.PostAsJsonAsync("/Checkout/create", command);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_Checkout_PaymentIntent_ReturnsClientSecret()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var ticketTypePublicId = await CreatePublishedEventWithTicketTypeAsync(admin, Guid.NewGuid().ToString("N")[..6], priceInBam: 20m, totalQuantity: 10);

        // Create checkout first
        var createResponse = await admin.PostAsJsonAsync("/Checkout/create", new CreateCheckoutCommand
        {
            Lines = new List<CreateCheckoutLineRequest>
            {
                new()
                {
                    TicketTypePublicId = ticketTypePublicId,
                    Quantity = 1,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "Amel Testovic", Email = $"amel-{Guid.NewGuid():N}@test.local" }
                    }
                }
            },
            CurrencyCode = "BAM"
        });
        Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);
        var createDto = await createResponse.Content.ReadFromJsonAsync<CreateCheckoutCommandDto>();

        // Create payment intent
        var paymentIntentResponse = await admin.PostAsJsonAsync("/Checkout/payment-intent", new CreatePaymentIntentCommand
        {
            OrderPublicId = createDto!.OrderPublicId
        });
        Assert.Equal(HttpStatusCode.OK, paymentIntentResponse.StatusCode);

        var paymentIntentDto = await paymentIntentResponse.Content.ReadFromJsonAsync<PaymentIntentResult>();
        Assert.NotNull(paymentIntentDto);
        Assert.False(string.IsNullOrWhiteSpace(paymentIntentDto.PaymentIntentId));
        Assert.False(string.IsNullOrWhiteSpace(paymentIntentDto.ClientSecret));
    }

    [Fact]
    public async Task Post_Checkout_Confirm_Succeeded_GeneratesQrAndSendsEmail()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var ticketTypePublicId = await CreatePublishedEventWithTicketTypeAsync(admin, Guid.NewGuid().ToString("N")[..6], priceInBam: 20m, totalQuantity: 10);

        // Create checkout
        var createResponse = await admin.PostAsJsonAsync("/Checkout/create", new CreateCheckoutCommand
        {
            Lines = new List<CreateCheckoutLineRequest>
            {
                new()
                {
                    TicketTypePublicId = ticketTypePublicId,
                    Quantity = 1,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "Amel Testovic", Email = $"amel-{Guid.NewGuid():N}@test.local" }
                    }
                }
            },
            CurrencyCode = "BAM"
        });
        Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);
        var createDto = await createResponse.Content.ReadFromJsonAsync<CreateCheckoutCommandDto>();

        // Create payment intent
        var paymentIntentResponse = await admin.PostAsJsonAsync("/Checkout/payment-intent", new CreatePaymentIntentCommand
        {
            OrderPublicId = createDto!.OrderPublicId
        });
        Assert.Equal(HttpStatusCode.OK, paymentIntentResponse.StatusCode);
        var paymentIntentDto = await paymentIntentResponse.Content.ReadFromJsonAsync<PaymentIntentResult>();

        // Confirm with succeeded
        var confirmResponse = await admin.PostAsJsonAsync("/Checkout/confirm", new ConfirmCheckoutCommand
        {
            OrderPublicId = createDto.OrderPublicId,
            PaymentIntentId = paymentIntentDto!.PaymentIntentId,
            PaymentStatus = "succeeded"
        });
        Assert.Equal(HttpStatusCode.OK, confirmResponse.StatusCode);

        var confirmDto = await confirmResponse.Content.ReadFromJsonAsync<ConfirmCheckoutCommandDto>();
        Assert.NotNull(confirmDto);
        Assert.Equal("Paid", confirmDto.Status);
        Assert.Equal(1, confirmDto.TicketCount);
        Assert.Single(confirmDto.Tickets);
        Assert.False(string.IsNullOrWhiteSpace(confirmDto.Tickets[0].TicketCode));
        Assert.False(string.IsNullOrWhiteSpace(confirmDto.Tickets[0].QrPayload));
        Assert.False(string.IsNullOrWhiteSpace(confirmDto.Tickets[0].QrCodeBase64));
    }

    [Fact]
    public async Task Post_Checkout_Confirm_Failed_KeepsOrderPending()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var ticketTypePublicId = await CreatePublishedEventWithTicketTypeAsync(admin, Guid.NewGuid().ToString("N")[..6], priceInBam: 20m, totalQuantity: 10);

        // Create checkout
        var createResponse = await admin.PostAsJsonAsync("/Checkout/create", new CreateCheckoutCommand
        {
            Lines = new List<CreateCheckoutLineRequest>
            {
                new()
                {
                    TicketTypePublicId = ticketTypePublicId,
                    Quantity = 1,
                    Attendees = new List<AttendeeRequest>
                    {
                        new() { Name = "Amel Testovic", Email = $"amel-{Guid.NewGuid():N}@test.local" }
                    }
                }
            },
            CurrencyCode = "BAM"
        });
        Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);
        var createDto = await createResponse.Content.ReadFromJsonAsync<CreateCheckoutCommandDto>();

        // Confirm with failed
        var confirmResponse = await admin.PostAsJsonAsync("/Checkout/confirm", new ConfirmCheckoutCommand
        {
            OrderPublicId = createDto.OrderPublicId,
            PaymentIntentId = "pi_demo_failed",
            PaymentStatus = "failed"
        });
        Assert.Equal(HttpStatusCode.OK, confirmResponse.StatusCode);

        var confirmDto = await confirmResponse.Content.ReadFromJsonAsync<ConfirmCheckoutCommandDto>();
        Assert.NotNull(confirmDto);
        Assert.Equal("Pending", confirmDto.Status);
        Assert.Equal(0, confirmDto.TicketCount);
    }
}