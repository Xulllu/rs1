using Market.Application.Common;
using Market.Application.Modules.Events.EventCategories.Commands.Create;
using Market.Application.Modules.Events.EventCategories.Commands.Update;
using Market.Application.Modules.Events.EventCategories.Queries.GetById;
using Market.Application.Modules.Events.EventCategories.Queries.List;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.EventsTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class EventCategoriesIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public EventCategoriesIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private sealed record CreateIdResponse(int Id);

    [Fact]
    public async Task Post_EventCategories_NonAdmin_ReturnsForbidden()
    {
        var client = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        var response = await client.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
        {
            Name = $"Music-{Guid.NewGuid():N}"
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task EventCategories_Admin_FullCrudAndAutoSlug_Works()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anon = _factory.CreateClient();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];
        var createdIds = new List<int>();

        try
        {
            // Auto-generates slug from Name with Bosnian diacritics
            var r1 = await admin.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
            {
                Name = $"Džez Koncerti {uniqueSuffix}",
                IconName = "music_note",
                IsEnabled = true
            });
            Assert.Equal(HttpStatusCode.Created, r1.StatusCode);
            var id1 = (await r1.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;
            createdIds.Add(id1);

            var r2 = await admin.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
            {
                Name = $"A-Tech {uniqueSuffix}",
                Slug = $"a-tech-{uniqueSuffix}",
                IsEnabled = false
            });
            Assert.Equal(HttpStatusCode.Created, r2.StatusCode);
            var id2 = (await r2.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;
            createdIds.Add(id2);

            // Anonymous GetById verifies auto-generated slug
            var fetched = await anon.GetFromJsonAsync<GetEventCategoryByIdQueryDto>($"/EventCategories/{id1}");
            Assert.NotNull(fetched);
            Assert.Equal($"dzez-koncerti-{uniqueSuffix}", fetched.Slug);
            Assert.Equal("music_note", fetched.IconName);

            // Filter + sort by slug descending
            var list = await anon.GetFromJsonAsync<PageResult<ListEventCategoriesQueryDto>>(
                $"/EventCategories?search={uniqueSuffix}&sortBy=slug&sortDirection=desc");
            Assert.NotNull(list);
            Assert.Equal(2, list.TotalItems);
            Assert.Equal(id1, list.Items[0].Id);
            Assert.Equal(id2, list.Items[1].Id);

            // Update
            var updateResponse = await admin.PutAsJsonAsync($"/EventCategories/{id1}", new UpdateEventCategoryCommand
            {
                Name = $"Jazz Updated {uniqueSuffix}",
                Slug = $"jazz-updated-{uniqueSuffix}",
                IconName = null,
                IsEnabled = false
            });
            Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

            var updated = await anon.GetFromJsonAsync<GetEventCategoryByIdQueryDto>($"/EventCategories/{id1}");
            Assert.NotNull(updated);
            Assert.Equal($"jazz-updated-{uniqueSuffix}", updated.Slug);
            Assert.Null(updated.IconName);
            Assert.False(updated.IsEnabled);

            // Delete & verify 404
            var deleteResponse = await admin.DeleteAsync($"/EventCategories/{id1}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            createdIds.Remove(id1);

            var afterDelete = await anon.GetAsync($"/EventCategories/{id1}");
            Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
        }
        finally
        {
            foreach (var id in createdIds)
                await admin.DeleteAsync($"/EventCategories/{id}");
        }
    }

    [Fact]
    public async Task Post_EventCategories_DuplicateSlug_ReturnsConflict()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var slug = $"rock-{Guid.NewGuid():N}";

        var first = await admin.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
        {
            Name = "Rock",
            Slug = slug
        });
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var id = (await first.Content.ReadFromJsonAsync<CreateIdResponse>())!.Id;

        try
        {
            var duplicate = await admin.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
            {
                Name = "Rock Concerts",
                Slug = slug
            });
            Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        }
        finally
        {
            await admin.DeleteAsync($"/EventCategories/{id}");
        }
    }

    [Fact]
    public async Task Post_EventCategories_InvalidSlug_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsJsonAsync("/EventCategories", new CreateEventCategoryCommand
        {
            Name = "Sports",
            Slug = "Invalid Slug!"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}