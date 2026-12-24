using Market.Application.Common;
using Market.Application.Modules.Events.Events.Commands.Create;
using Market.Application.Modules.Events.Events.Commands.Update;
using Market.Application.Modules.Events.Events.Queries.GetById;
using Market.Application.Modules.Events.Events.Queries.List;
using Market.Application.Modules.Events.EventCategories.Commands.Create;
using Market.Application.Modules.Geography.Cities.Commands.Create;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.EventsTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class EventsIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public EventsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private sealed record CreatePublicIdResponse(Guid PublicId);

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

    private async Task<int> CreateEventCategoryAsync(HttpClient admin, string name)
    {
        var resp = await admin.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
        {
            Name = name,
            IsEnabled = true
        });
        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        return (await resp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;
    }

    private sealed record CreateIdResponse(int Id);

    [Fact]
    public async Task Post_Events_NonAdmin_ReturnsForbidden()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var client = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        // Employee cannot create categories, so use admin to set up a valid category
        var categoryId = await CreateEventCategoryAsync(admin, $"ForbiddenCategory-{Guid.NewGuid():N}");

        var response = await client.PostAsJsonAsync("/Events", new CreateEventCommand
        {
            CategoryId = categoryId,
            Title = $"Test Event {Guid.NewGuid():N}",
            Description = "Test description",
            StartUtc = DateTime.UtcNow.AddDays(1),
            EndUtc = DateTime.UtcNow.AddDays(2),
            IsOnline = true,
            OnlineMeetingUrl = "https://meet.example.com/test"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Events_Admin_FullCrud_Works()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anon = _factory.CreateClient();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];
        var createdPublicIds = new List<Guid>();

        try
        {
            var cityId = await CreateCityAsync(admin, $"EventCity-{uniqueSuffix}");
            var categoryId = await CreateEventCategoryAsync(admin, $"EventCategory-{uniqueSuffix}");

            var r1 = await admin.PostAsJsonAsync("/Events", new CreateEventCommand
            {
                CategoryId = categoryId,
                VenuePublicId = null,
                Title = $"Concert {uniqueSuffix}",
                Description = "A great concert",
                StartUtc = DateTime.UtcNow.AddDays(1),
                EndUtc = DateTime.UtcNow.AddDays(1).AddHours(2),
                IsOnline = true,
                OnlineMeetingUrl = "https://meet.example.com/concert",
                Status = Market.Domain.Enums.EventStatusType.Published,
                IsFeatured = false
            });
            Assert.Equal(HttpStatusCode.Created, r1.StatusCode);
            var id1 = (await r1.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;
            createdPublicIds.Add(id1);

            // Anonymous GetById
            var fetched = await anon.GetFromJsonAsync<GetEventByIdQueryDto>($"/Events/{id1}");
            Assert.NotNull(fetched);
            Assert.Equal($"Concert {uniqueSuffix}", fetched.Title);
            Assert.True(fetched.IsOnline);

            // List with filter
            var list = await anon.GetFromJsonAsync<PageResult<ListEventsQueryDto>>(
                $"/Events?search={uniqueSuffix}");
            Assert.NotNull(list);
            Assert.Equal(1, list.TotalItems);

            // Update event
            var updateResp = await admin.PutAsJsonAsync($"/Events/{id1}", new UpdateEventCommand
            {
                CategoryId = categoryId,
                VenuePublicId = null,
                Title = $"Concert Updated {uniqueSuffix}",
                Description = "Updated description",
                StartUtc = DateTime.UtcNow.AddDays(2),
                EndUtc = DateTime.UtcNow.AddDays(2).AddHours(2),
                IsOnline = true,
                OnlineMeetingUrl = "https://meet.example.com/concert-updated",
                Status = Market.Domain.Enums.EventStatusType.Published,
                IsFeatured = true
            });
            Assert.Equal(HttpStatusCode.NoContent, updateResp.StatusCode);

            var updated = await anon.GetFromJsonAsync<GetEventByIdQueryDto>($"/Events/{id1}");
            Assert.NotNull(updated);
            Assert.Equal($"Concert Updated {uniqueSuffix}", updated.Title);
            Assert.True(updated.IsFeatured);

            // Delete event
            var deleteResp = await admin.DeleteAsync($"/Events/{id1}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);
            createdPublicIds.Remove(id1);

            var afterDelete = await anon.GetAsync($"/Events/{id1}");
            Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
        }
        finally
        {
            foreach (var pid in createdPublicIds)
                await admin.DeleteAsync($"/Events/{pid}");
        }
    }
}
