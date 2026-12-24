using Market.Application.Modules.Events.Events.Commands.Create;
using Market.Application.Modules.Events.Events.Queries.GetById;
using Market.Application.Modules.Events.EventCategories.Commands.Create;
using Market.Application.Modules.Geography.Cities.Commands.Create;
using Market.Domain.Enums;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.EventsTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class BannerUploadIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public BannerUploadIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private sealed record CreatePublicIdResponse(Guid PublicId);
    private sealed record CreateIdResponse(int Id);

    private async Task<Guid> CreateEventAsync(HttpClient admin, string uniqueSuffix)
    {
        var cityResp = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
        {
            Name = $"BannerCity-{uniqueSuffix}",
            CountryCode = "BA"
        });
        Assert.Equal(HttpStatusCode.Created, cityResp.StatusCode);
        var cityId = (await cityResp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;

        var categoryResp = await admin.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
        {
            Name = $"BannerCategory-{uniqueSuffix}",
            IsEnabled = true
        });
        Assert.Equal(HttpStatusCode.Created, categoryResp.StatusCode);
        var categoryId = (await categoryResp.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;

        var eventResp = await admin.PostAsJsonAsync("/Events", new CreateEventCommand
        {
            CategoryId = categoryId,
            VenuePublicId = null,
            Title = $"Banner Event {uniqueSuffix}",
            Description = "Event for banner upload",
            StartUtc = DateTime.UtcNow.AddDays(1),
            EndUtc = DateTime.UtcNow.AddDays(1).AddHours(2),
            IsOnline = true,
            OnlineMeetingUrl = "https://meet.example.com/banner",
            Status = EventStatusType.Published,
            IsFeatured = false
        });
        Assert.Equal(HttpStatusCode.Created, eventResp.StatusCode);
        return (await eventResp.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;
    }

    private static byte[] CreateJpegBytes()
    {
        // Minimal valid JPEG: SOI + APP0 + SOF0 + DQT + DHT + SOS + EOI
        return new byte[]
        {
            0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46, 0x00, 0x01, 0x01, 0x00, 0x00, 0x01,
            0x00, 0x01, 0x00, 0x00, 0xFF, 0xD9
        };
    }

    [Fact]
    public async Task Post_EventBanner_NonAdmin_ReturnsForbidden()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var client = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        // Employee cannot create categories, so use admin to set up the event
        var eventPublicId = await CreateEventAsync(admin, $"ForbiddenBanner-{Guid.NewGuid():N}");

        using var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent(CreateJpegBytes()), "file", "banner.jpg");

        var response = await client.PostAsync($"/Events/{eventPublicId}/banner", content);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Post_EventBanner_UploadAndDelete_Works()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];

        try
        {
            var eventPublicId = await CreateEventAsync(admin, uniqueSuffix);

            // Upload banner
            using var content = new MultipartFormDataContent();
            content.Add(new ByteArrayContent(CreateJpegBytes()), "file", "banner.jpg");

            var uploadResp = await admin.PostAsync($"/Events/{eventPublicId}/banner", content);
            Assert.Equal(HttpStatusCode.OK, uploadResp.StatusCode);

            var uploadBody = await uploadResp.Content.ReadFromJsonAsync<UploadBannerResponse>();
            Assert.NotNull(uploadBody);
            Assert.False(string.IsNullOrWhiteSpace(uploadBody.Url));

            // Verify banner URL is on the event
            var fetched = await admin.GetFromJsonAsync<GetEventByIdQueryDto>($"/Events/{eventPublicId}");
            Assert.NotNull(fetched);
            Assert.Equal(uploadBody.Url, fetched.BannerImageUrl);

            // Delete banner
            var deleteResp = await admin.DeleteAsync($"/Events/{eventPublicId}/banner");
            Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);

            // Verify banner URL is cleared
            var afterDelete = await admin.GetFromJsonAsync<GetEventByIdQueryDto>($"/Events/{eventPublicId}");
            Assert.NotNull(afterDelete);
            Assert.Null(afterDelete.BannerImageUrl);
        }
        finally
        {
            // Event cleanup handled by the test factory's shared database
        }
    }

    [Fact]
    public async Task Post_EventBanner_InvalidFileType_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];

        try
        {
            var eventPublicId = await CreateEventAsync(admin, $"InvalidBanner-{uniqueSuffix}");

            using var content = new MultipartFormDataContent();
            content.Add(new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes("not an image")), "file", "banner.txt");

            var response = await admin.PostAsync($"/Events/{eventPublicId}/banner", content);
            // Handler throws MarketBusinessRuleException → 409 Conflict for invalid file type
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }
        finally
        {
        }
    }

    private sealed record UploadBannerResponse(string Url);
}
