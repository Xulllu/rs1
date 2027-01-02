using Market.Application.Common;
using Market.Application.Modules.Geography.Cities.Commands.Create;
using Market.Application.Modules.Geography.Venues.Commands.Create;
using Market.Application.Modules.Geography.Venues.Commands.Update;
using Market.Application.Modules.Geography.Venues.Queries.GetById;
using Market.Application.Modules.Geography.Venues.Queries.List;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.GeographyTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class VenuesIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public VenuesIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private sealed record CreatePublicIdResponse(Guid PublicId);

    private async Task<Guid> CreateCityAsync(HttpClient admin, string name, bool isEnabled = true)
    {
        var resp = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
        {
            Name = name,
            CountryCode = "BA",
            IsEnabled = isEnabled
        });
        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        return (await resp.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;
    }

    [Fact]
    public async Task Post_Venues_NonAdmin_ReturnsForbidden()
    {
        var employee = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        var response = await employee.PostAsJsonAsync("/Venues", new CreateVenueCommand
        {
            CityPublicId = Guid.Empty,
            Name = "Skenderija",
            Address = "Terezija bb",
            Capacity = 5000
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Venues_Admin_FullCrudAndFilteringSorting_Works()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anon = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];

        var cityId = await CreateCityAsync(admin, $"VenueCity-{suffix}");
        var createdVenueIds = new List<Guid>();

        try
        {
            var r1 = await admin.PostAsJsonAsync("/Venues", new CreateVenueCommand
            {
                CityPublicId = cityId,
                Name = $"Small Hall {suffix}",
                Address = "Ulica 1",
                Capacity = 300,
                Latitude = 43.8563m,
                Longitude = 18.4131m,
                IsEnabled = true
            });
            Assert.Equal(HttpStatusCode.Created, r1.StatusCode);
            var id1 = (await r1.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;
            createdVenueIds.Add(id1);

            var r2 = await admin.PostAsJsonAsync("/Venues", new CreateVenueCommand
            {
                CityPublicId = cityId,
                Name = $"Big Arena {suffix}",
                Address = "Ulica 2",
                Capacity = 8000,
                IsEnabled = false
            });
            Assert.Equal(HttpStatusCode.Created, r2.StatusCode);
            var id2 = (await r2.Content.ReadFromJsonAsync<CreatePublicIdResponse>())!.PublicId;
            createdVenueIds.Add(id2);

            // Anonymous GetById
            var fetched = await anon.GetFromJsonAsync<GetVenueByIdQueryDto>($"/Venues/{id1}");
            Assert.NotNull(fetched);
            Assert.Equal($"Small Hall {suffix}", fetched.Name);
            Assert.Equal($"VenueCity-{suffix}", fetched.CityName);
            Assert.Equal(43.8563m, fetched.Latitude);
            Assert.Equal(18.4131m, fetched.Longitude);

            // Filter by cityId + sort by capacity descending
            var list = await anon.GetFromJsonAsync<PageResult<ListVenuesQueryDto>>(
                $"/Venues?cityPublicId={cityId}&sortBy=capacity&sortDirection=desc");
            Assert.NotNull(list);
            Assert.Equal(2, list.TotalItems);
            Assert.Equal(id2, list.Items[0].PublicId);
            Assert.Equal(id1, list.Items[1].PublicId);

            // Filter by minCapacity + maxCapacity
            var filtered = await anon.GetFromJsonAsync<PageResult<ListVenuesQueryDto>>(
                $"/Venues?cityId={cityId}&minCapacity=100&maxCapacity=1000");
            Assert.NotNull(filtered);
            Assert.Single(filtered.Items);
            Assert.Equal(id1, filtered.Items[0].PublicId);

            // Deleting a city that still has venues should return 409 Conflict
            var deleteCityResp = await admin.DeleteAsync($"/Cities/{cityId}");
            Assert.Equal(HttpStatusCode.Conflict, deleteCityResp.StatusCode);

            // Update venue
            var updateResp = await admin.PutAsJsonAsync($"/Venues/{id1}", new UpdateVenueCommand
            {
                CityPublicId = cityId,
                Name = $"Small Hall Updated {suffix}",
                Address = "Ulica 1A",
                Capacity = 450,
                Latitude = null,
                Longitude = null,
                IsEnabled = false
            });
            Assert.Equal(HttpStatusCode.NoContent, updateResp.StatusCode);

            var updated = await anon.GetFromJsonAsync<GetVenueByIdQueryDto>($"/Venues/{id1}");
            Assert.NotNull(updated);
            Assert.Equal($"Small Hall Updated {suffix}", updated.Name);
            Assert.Equal(450, updated.Capacity);
            Assert.Null(updated.Latitude);
            Assert.False(updated.IsEnabled);

            // Delete & verify 404
            var deleteResp = await admin.DeleteAsync($"/Venues/{id1}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);
            createdVenueIds.Remove(id1);

            var afterDelete = await anon.GetAsync($"/Venues/{id1}");
            Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
        }
        finally
        {
            foreach (var vId in createdVenueIds)
                await admin.DeleteAsync($"/Venues/{vId}");

            await admin.DeleteAsync($"/Cities/{cityId}");
        }
    }

    [Fact]
    public async Task Post_Venues_InvalidCoordinatesOrHalfPair_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var onlyLat = await admin.PostAsJsonAsync("/Venues", new CreateVenueCommand
        {
            CityPublicId = Guid.Empty,
            Name = "Incomplete GPS",
            Address = "Test 1",
            Capacity = 100,
            Latitude = 43.85m,
            Longitude = null
        });
        Assert.Equal(HttpStatusCode.BadRequest, onlyLat.StatusCode);

        var outOfRange = await admin.PostAsJsonAsync("/Venues", new CreateVenueCommand
        {
            CityPublicId = Guid.Empty,
            Name = "Bad GPS",
            Address = "Test 2",
            Capacity = 100,
            Latitude = 95m,
            Longitude = 18m
        });
        Assert.Equal(HttpStatusCode.BadRequest, outOfRange.StatusCode);
    }

    [Fact]
    public async Task Post_Venues_DisabledCity_ReturnsConflict()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var cityId = await CreateCityAsync(admin, $"DisabledCity-{Guid.NewGuid():N}", isEnabled: false);

        try
        {
            var resp = await admin.PostAsJsonAsync("/Venues", new CreateVenueCommand
            {
                CityPublicId = cityId,
                Name = "Test Hall",
                Address = "Test 1",
                Capacity = 200
            });

            Assert.Equal(HttpStatusCode.Conflict, resp.StatusCode);
        }
        finally
        {
            await admin.DeleteAsync($"/Cities/{cityId}");
        }
    }
}