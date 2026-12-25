using Market.Application.Modules.Events.EventCategories.Commands.Create;
using Market.Application.Modules.Events.Events.Commands.Create;
using Market.Domain.Enums;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.EventsTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class EventFavoritesIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public EventFavoritesIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private sealed record CreatePublicIdResponse(Guid PublicId);
    private sealed record CreateIdResponse(int Id);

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

    [Fact]
    public async Task Post_Favorite_NonAuthenticated_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsync("/Events/00000000-0000-0000-0000-000000000000/favorite", null);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Favorite_Toggle_AddAndRemove_Works()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anon = _factory.CreateClient();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];

        // Create a published event first
        var categoryId = await CreateEventCategoryAsync(admin, $"FavCategory-{uniqueSuffix}");
        var createResponse = await admin.PostAsJsonAsync("/Events", new CreateEventCommand
        {
            CategoryId = categoryId,
            Title = $"Favorite Test Event {uniqueSuffix}",
            Description = "Test",
            StartUtc = DateTime.UtcNow.AddDays(7),
            EndUtc = DateTime.UtcNow.AddDays(8),
            IsOnline = true,
            OnlineMeetingUrl = "https://meet.example.com",
            Status = EventStatusType.Published
        });
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var publicId = (await createResponse.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;

        try
        {
            // Add favorite
            var addResponse = await admin.PostAsync($"/Events/{publicId}/favorite", null);
            Assert.Equal(HttpStatusCode.OK, addResponse.StatusCode);
            var addResult = await addResponse.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
            Assert.True(addResult.GetProperty("isAdded").GetBoolean());

            // Get my favorites
            var favs = await admin.GetFromJsonAsync<List<System.Text.Json.JsonElement>>("/Events/favorites");
            Assert.NotNull(favs);
            Assert.Contains(favs, f => f.GetProperty("publicId").GetGuid() == publicId);

            // Remove favorite
            var removeResponse = await admin.PostAsync($"/Events/{publicId}/favorite", null);
            Assert.Equal(HttpStatusCode.OK, removeResponse.StatusCode);
            var removeResult = await removeResponse.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
            Assert.False(removeResult.GetProperty("isAdded").GetBoolean());

            // Anonymous cannot toggle
            var anonResponse = await anon.PostAsync($"/Events/{publicId}/favorite", null);
            Assert.Equal(HttpStatusCode.Unauthorized, anonResponse.StatusCode);
        }
        finally
        {
            await admin.DeleteAsync($"/Events/{publicId}");
        }
    }
}