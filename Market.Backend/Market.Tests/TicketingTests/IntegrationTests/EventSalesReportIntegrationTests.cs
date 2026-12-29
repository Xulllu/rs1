using Market.Application.Modules.Geography.Cities.Commands.Create;
using Market.Application.Modules.Events.EventCategories.Commands.Create;
using Market.Application.Modules.Events.Events.Commands.Create;
using Market.Application.Modules.Events.Events.Queries.GetById;
using Market.Application.Modules.Ticketing.Orders.Queries.GetSalesReport;
using Market.Domain.Enums;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.TicketingTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class EventSalesReportIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public EventSalesReportIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private sealed record CreateIdResponse(int Id);
    private sealed record CreatePublicIdResponse(Guid PublicId);

    private async Task<int> CreatePublishedEventAsync(HttpClient admin, string uniqueSuffix)
    {
        // City
        var cityResp = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
        {
            Name = $"SalesCity-{uniqueSuffix}",
            CountryCode = "BA"
        });
        Assert.Equal(HttpStatusCode.Created, cityResp.StatusCode);
        var cityId = (await cityResp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;

        // Category
        var categoryResp = await admin.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
        {
            Name = $"SalesCategory-{uniqueSuffix}",
            IsEnabled = true
        });
        Assert.Equal(HttpStatusCode.Created, categoryResp.StatusCode);
        var categoryId = (await categoryResp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;

        // Event
        var eventResp = await admin.PostAsJsonAsync("/Events", new CreateEventCommand
        {
            CategoryId = categoryId,
            VenuePublicId = null,
            Title = $"Sales Event {uniqueSuffix}",
            Description = "Event for sales report tests",
            StartUtc = DateTime.UtcNow.AddDays(1),
            EndUtc = DateTime.UtcNow.AddDays(1).AddHours(2),
            IsOnline = true,
            OnlineMeetingUrl = "https://meet.example.com/sales",
            Status = EventStatusType.Published,
            IsFeatured = false
        });
        Assert.Equal(HttpStatusCode.Created, eventResp.StatusCode);
        var eventPublicId = (await eventResp.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;

        // Fetch event by publicId to get the database int Id
        var fetched = await admin.GetFromJsonAsync<GetEventByIdQueryDto>($"/Events/{eventPublicId}");
        return fetched!.Id;
    }

    [Fact]
    public async Task Get_EventSalesReport_NonAdmin_ReturnsForbidden()
    {
        var admin = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.AdminEmail,
            CustomWebApplicationFactory<Program>.AdminPassword);
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];
        var eventId = await CreatePublishedEventAsync(admin, uniqueSuffix);

        var employee = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        var response = await employee.GetAsync($"/Orders/{eventId}/sales-report");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_EventSalesReport_Admin_ValidEvent_ReturnsPdf()
    {
        var admin = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.AdminEmail,
            CustomWebApplicationFactory<Program>.AdminPassword);
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];
        var eventId = await CreatePublishedEventAsync(admin, uniqueSuffix);

        var response = await admin.GetAsync($"/Orders/{eventId}/sales-report?fromUtc=2026-01-01&toUtc=2026-12-31");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Get_EventSalesReport_Admin_InvalidEventId_ReturnsNotFound()
    {
        var admin = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.AdminEmail,
            CustomWebApplicationFactory<Program>.AdminPassword);

        var response = await admin.GetAsync("/Orders/99999/sales-report");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}