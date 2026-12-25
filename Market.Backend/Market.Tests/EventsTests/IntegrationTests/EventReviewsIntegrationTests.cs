using Market.Application.Modules.Events.EventCategories.Commands.Create;
using Market.Application.Modules.Events.Events.Commands.Create;
using Market.Domain.Enums;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.EventsTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class EventReviewsIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public EventReviewsIntegrationTests(CustomWebApplicationFactory<Program> factory)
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
    public async Task Review_CreateAndUpdate_Works()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anon = _factory.CreateClient();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];

        // Create a published event
        var categoryId = await CreateEventCategoryAsync(admin, $"ReviewCategory-{uniqueSuffix}");
        var createResponse = await admin.PostAsJsonAsync("/Events", new CreateEventCommand
        {
            CategoryId = categoryId,
            Title = $"Review Test Event {uniqueSuffix}",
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
            // Create review
            var createReview = await admin.PostAsJsonAsync($"/Events/{publicId}/reviews", new
            {
                Rating = 5,
                Comment = "Great event!"
            });
            Assert.Equal(HttpStatusCode.Created, createReview.StatusCode);
            var reviewId = (await createReview.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>()).GetProperty("id").GetInt32();

            // Get reviews
            var reviews = await anon.GetFromJsonAsync<List<System.Text.Json.JsonElement>>($"/Events/{publicId}/reviews");
            Assert.NotNull(reviews);
            Assert.Single(reviews);
            Assert.Equal(5, reviews![0].GetProperty("rating").GetInt32());

            // Update review
            var updateReview = await admin.PutAsJsonAsync($"/Events/reviews/{reviewId}", new
            {
                Rating = 4,
                Comment = "Updated comment"
            });
            Assert.Equal(HttpStatusCode.NoContent, updateReview.StatusCode);

            // Verify update
            var updatedReviews = await anon.GetFromJsonAsync<List<System.Text.Json.JsonElement>>($"/Events/{publicId}/reviews");
            Assert.Equal(4, updatedReviews![0].GetProperty("rating").GetInt32());
            Assert.Equal("Updated comment", updatedReviews[0].GetProperty("comment").GetString());

            // Delete review
            var deleteReview = await admin.DeleteAsync($"/Events/reviews/{reviewId}");
            Assert.Equal(HttpStatusCode.NoContent, deleteReview.StatusCode);

            var afterDelete = await anon.GetFromJsonAsync<List<System.Text.Json.JsonElement>>($"/Events/{publicId}/reviews");
            Assert.Empty(afterDelete);
        }
        finally
        {
            await admin.DeleteAsync($"/Events/{publicId}");
        }
    }

    [Fact]
    public async Task Review_DuplicateReview_ReturnsConflict()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];

        var categoryId = await CreateEventCategoryAsync(admin, $"DupCategory-{uniqueSuffix}");
        var createResponse = await admin.PostAsJsonAsync("/Events", new CreateEventCommand
        {
            CategoryId = categoryId,
            Title = $"Dup Review Event {uniqueSuffix}",
            Description = "Test",
            StartUtc = DateTime.UtcNow.AddDays(7),
            EndUtc = DateTime.UtcNow.AddDays(8),
            IsOnline = true,
            OnlineMeetingUrl = "https://meet.example.com",
            Status = EventStatusType.Published
        });
        var publicId = (await createResponse.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;

        try
        {
            await admin.PostAsJsonAsync($"/Events/{publicId}/reviews", new { Rating = 5, Comment = "First" });
            var duplicate = await admin.PostAsJsonAsync($"/Events/{publicId}/reviews", new { Rating = 3, Comment = "Second" });
            Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        }
        finally
        {
            await admin.DeleteAsync($"/Events/{publicId}");
        }
    }
}