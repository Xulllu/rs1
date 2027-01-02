using Market.Application.Common;
using Market.Application.Modules.Events.Tags.Commands.Create;
using Market.Application.Modules.Events.Tags.Commands.Delete;
using Market.Application.Modules.Events.Tags.Commands.Update;
using Market.Application.Modules.Events.Tags.Queries.GetById;
using Market.Application.Modules.Events.Tags.Queries.List;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.EventsTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class TagsIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public TagsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private sealed record CreateIdResponse(Guid PublicId);

    [Fact]
    public async Task Post_Tags_NonAdmin_ReturnsForbidden()
    {
        var client = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        var response = await client.PostAsJsonAsync("/Tags", new CreateTagCommand
        {
            Name = $"Music-{Guid.NewGuid():N}"
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Tags_Admin_FullCrudAndAutoSlug_Works()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anon = _factory.CreateClient();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];
        var createdIds = new List<Guid>();

        try
        {
            // Auto-generates slug from Name
            var r1 = await admin.PostAsJsonAsync("/Tags", new CreateTagCommand
            {
                Name = $"Concert {uniqueSuffix}"
            });
            Assert.Equal(HttpStatusCode.Created, r1.StatusCode);
            var publicId1 = (await r1.Content.ReadFromJsonAsync<CreateIdResponse>())!.PublicId;
            createdIds.Add(publicId1);

            // Custom slug
            var r2 = await admin.PostAsJsonAsync("/Tags", new CreateTagCommand
            {
                Name = $"Festival {uniqueSuffix}",
                Slug = $"festival-{uniqueSuffix}"
            });
            Assert.Equal(HttpStatusCode.Created, r2.StatusCode);
            var publicId2 = (await r2.Content.ReadFromJsonAsync<CreateIdResponse>())!.PublicId;
            createdIds.Add(publicId2);

            // Anonymous GetById verifies auto-generated slug
            var fetched = await anon.GetFromJsonAsync<GetTagByIdQueryDto>($"/Tags/{publicId1}");
            Assert.NotNull(fetched);
            Assert.Equal($"concert-{uniqueSuffix}", fetched.Slug);
            Assert.Equal($"Concert {uniqueSuffix}", fetched.Name);

            // Filter + sort by name
            var list = await anon.GetFromJsonAsync<PageResult<ListTagsQueryDto>>(
                $"/Tags?search={uniqueSuffix}&sortBy=name&sortDirection=asc");
            Assert.NotNull(list);
            Assert.Equal(2, list.TotalItems);

            // Update tag
            var updateResp = await admin.PutAsJsonAsync($"/Tags/{publicId1}", new UpdateTagCommand
            {
                Name = $"Concert Updated {uniqueSuffix}",
                Slug = $"concert-updated-{uniqueSuffix}"
            });
            Assert.Equal(HttpStatusCode.NoContent, updateResp.StatusCode);

            var updated = await anon.GetFromJsonAsync<GetTagByIdQueryDto>($"/Tags/{publicId1}");
            Assert.NotNull(updated);
            Assert.Equal($"Concert Updated {uniqueSuffix}", updated.Name);
            Assert.Equal($"concert-updated-{uniqueSuffix}", updated.Slug);

            // Delete tag
            var deleteResp = await admin.DeleteAsync($"/Tags/{publicId2}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);
            createdIds.Remove(publicId2);

            var afterDelete = await anon.GetAsync($"/Tags/{publicId2}");
            Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
        }
        finally
        {
            foreach (var id in createdIds)
                await admin.DeleteAsync($"/Tags/{id}");
        }
    }

    [Fact]
    public async Task Post_Tags_DuplicateSlug_ReturnsConflict()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];

        try
        {
            var r1 = await admin.PostAsJsonAsync("/Tags", new CreateTagCommand
            {
                Name = $"Unique Tag {uniqueSuffix}",
                Slug = $"unique-tag-{uniqueSuffix}"
            });
            Assert.Equal(HttpStatusCode.Created, r1.StatusCode);

            var r2 = await admin.PostAsJsonAsync("/Tags", new CreateTagCommand
            {
                Name = $"Another Tag {uniqueSuffix}",
                Slug = $"unique-tag-{uniqueSuffix}"
            });
            Assert.Equal(HttpStatusCode.Conflict, r2.StatusCode);
        }
        finally
        {
            // Cleanup best-effort
        }
    }
}
