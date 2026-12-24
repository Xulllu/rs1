using Market.Application.Common;
using Market.Application.Modules.Events.TicketTypes.Commands.Create;
using Market.Application.Modules.Events.TicketTypes.Commands.Update;
using Market.Application.Modules.Events.TicketTypes.Queries.GetById;
using Market.Application.Modules.Events.TicketTypes.Queries.List;
using Market.Application.Modules.Events.Events.Commands.Create;
using Market.Application.Modules.Events.EventCategories.Commands.Create;
using Market.Application.Modules.Geography.Cities.Commands.Create;
using Market.Domain.Enums;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.EventsTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class TicketTypesIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public TicketTypesIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private sealed record CreatePublicIdResponse(Guid PublicId);
    private sealed record CreateIdResponse(int Id);

    private async Task<Guid> CreateEventAsync(HttpClient admin, string uniqueSuffix)
    {
        var cityResp = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
        {
            Name = $"TicketCity-{uniqueSuffix}",
            CountryCode = "BA"
        });
        Assert.Equal(HttpStatusCode.Created, cityResp.StatusCode);
        var cityId = (await cityResp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;

        var categoryResp = await admin.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
        {
            Name = $"TicketCategory-{uniqueSuffix}",
            IsEnabled = true
        });
        Assert.Equal(HttpStatusCode.Created, categoryResp.StatusCode);
        var categoryId = (await categoryResp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;

        var eventResp = await admin.PostAsJsonAsync("/Events", new CreateEventCommand
        {
            CategoryId = categoryId,
            VenuePublicId = null,
            Title = $"Ticket Event {uniqueSuffix}",
            Description = "Event for ticket types",
            StartUtc = DateTime.UtcNow.AddDays(1),
            EndUtc = DateTime.UtcNow.AddDays(1).AddHours(2),
            IsOnline = true,
            OnlineMeetingUrl = "https://meet.example.com/ticket",
            Status = EventStatusType.Published,
            IsFeatured = false
        });
        Assert.Equal(HttpStatusCode.Created, eventResp.StatusCode);
        return (await eventResp.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;
    }

    private async Task<int> CreateCityAsync(HttpClient admin, string name, bool isEnabled = true)
    {
        var resp = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
        {
            Name = name,
            CountryCode = "BA",
            IsEnabled = isEnabled
        });
        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        return (await resp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;
    }

    [Fact]
    public async Task Post_TicketTypes_NonAdmin_ReturnsForbidden()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var client = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        // Employee cannot create categories, so use admin to set up the event
        var eventPublicId = await CreateEventAsync(admin, $"Forbidden-{Guid.NewGuid():N}");

        var response = await client.PostAsJsonAsync("/TicketTypes", new CreateTicketTypeCommand
        {
            EventPublicId = eventPublicId,
            Name = "VIP",
            PriceInBam = 25.00m,
            TotalQuantity = 100,
            MaxPerOrder = 4
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task TicketTypes_Admin_FullCrud_Works()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anon = _factory.CreateClient();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];
        var createdPublicIds = new List<Guid>();

        try
        {
            var eventPublicId = await CreateEventAsync(admin, uniqueSuffix);

            var r1 = await admin.PostAsJsonAsync("/TicketTypes", new CreateTicketTypeCommand
            {
                EventPublicId = eventPublicId,
                Name = $"VIP {uniqueSuffix}",
                Description = "VIP ticket",
                PriceInBam = 50.00m,
                TotalQuantity = 100,
                MaxPerOrder = 4,
                IsActive = true
            });
            Assert.Equal(HttpStatusCode.Created, r1.StatusCode);
            var id1 = (await r1.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;
            createdPublicIds.Add(id1);

            // Anonymous GetById
            var fetched = await anon.GetFromJsonAsync<GetTicketTypeByIdQueryDto>($"/TicketTypes/{id1}");
            Assert.NotNull(fetched);
            Assert.Equal($"VIP {uniqueSuffix}", fetched.Name);
            Assert.Equal(50.00m, fetched.PriceInBam);
            Assert.Equal(100, fetched.TotalQuantity);

            // List
            var list = await anon.GetFromJsonAsync<PageResult<ListTicketTypesQueryDto>>(
                $"/TicketTypes?eventPublicId={eventPublicId}");
            Assert.NotNull(list);
            Assert.Equal(1, list.TotalItems);

            // Update
            var updateResp = await admin.PutAsJsonAsync($"/TicketTypes/{id1}", new UpdateTicketTypeCommand
            {
                Name = $"VIP Updated {uniqueSuffix}",
                Description = "Updated VIP",
                PriceInBam = 75.00m,
                TotalQuantity = 150,
                MaxPerOrder = 2,
                IsActive = true
            });
            Assert.Equal(HttpStatusCode.NoContent, updateResp.StatusCode);

            var updated = await anon.GetFromJsonAsync<GetTicketTypeByIdQueryDto>($"/TicketTypes/{id1}");
            Assert.NotNull(updated);
            Assert.Equal($"VIP Updated {uniqueSuffix}", updated.Name);
            Assert.Equal(75.00m, updated.PriceInBam);
            Assert.Equal(150, updated.TotalQuantity);

            // Delete
            var deleteResp = await admin.DeleteAsync($"/TicketTypes/{id1}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);
            createdPublicIds.Remove(id1);

            var afterDelete = await anon.GetAsync($"/TicketTypes/{id1}");
            Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
        }
        finally
        {
            foreach (var pid in createdPublicIds)
                await admin.DeleteAsync($"/TicketTypes/{pid}");
        }
    }
}
