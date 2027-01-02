using Market.Application.Common;
using Market.Application.Modules.Geography.Cities.Commands.Create;
using Market.Application.Modules.Geography.Cities.Commands.Update;
using Market.Application.Modules.Geography.Cities.Queries.GetById;
using Market.Application.Modules.Geography.Cities.Queries.List;
using System.Net;
using System.Net.Http.Json;
using Market.Application.Modules.Geography.Cities.Queries.Lookup;

namespace Market.Tests.GeographyTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class CitiesIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public CitiesIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private sealed record CreateIdResponse(Guid PublicId);

    [Fact]
    public async Task Post_Cities_NonAdmin_ReturnsForbidden()
    {
        var client = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        var response = await client.PostAsJsonAsync("/Cities", new CreateCityCommand
        {
            Name = $"Mostar-{Guid.NewGuid():N}",
            CountryCode = "BA"
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Cities_Admin_FullCrudAndFilteringSorting_Works()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anon = _factory.CreateClient();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];
        var createdIds = new List<Guid>();

        try
        {
            var r1 = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
            {
                Name = $"AlphaCity-{uniqueSuffix}",
                CountryCode = "ba",
                IsEnabled = true
            });
            Assert.Equal(HttpStatusCode.Created, r1.StatusCode);
            var publicId1 = (await r1.Content.ReadFromJsonAsync<CreateIdResponse>())!.PublicId;
            createdIds.Add(publicId1);

            var r2 = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
            {
                Name = $"ZetaCity-{uniqueSuffix}",
                CountryCode = "HR",
                IsEnabled = false
            });
            Assert.Equal(HttpStatusCode.Created, r2.StatusCode);
            var publicId2 = (await r2.Content.ReadFromJsonAsync<CreateIdResponse>())!.PublicId;
            createdIds.Add(publicId2);

            // Anonymous GetById
            var fetched = await anon.GetFromJsonAsync<GetCityByIdQueryDto>($"/Cities/{publicId1}");
            Assert.NotNull(fetched);
            Assert.Equal($"AlphaCity-{uniqueSuffix}", fetched.Name);
            Assert.Equal("BA", fetched.CountryCode);

            // Filter by search + sort descending by name
            var list = await anon.GetFromJsonAsync<PageResult<ListCitiesQueryDto>>(
                $"/Cities?search={uniqueSuffix}&sortBy=name&sortDirection=desc");
            Assert.NotNull(list);
            Assert.Equal(2, list.TotalItems);
            Assert.Equal(publicId2, list.Items[0].PublicId);
            Assert.Equal(publicId1, list.Items[1].PublicId);

            // Filter by countryCode + onlyEnabled
            var filtered = await anon.GetFromJsonAsync<PageResult<ListCitiesQueryDto>>(
                $"/Cities?search={uniqueSuffix}&countryCode=BA&onlyEnabled=true");
            Assert.NotNull(filtered);
            Assert.Single(filtered.Items);
            Assert.Equal(publicId1, filtered.Items[0].PublicId);

            // Update
            var updateResponse = await admin.PutAsJsonAsync($"/Cities/{publicId1}", new UpdateCityCommand
            {
                Name = $"AlphaUpdated-{uniqueSuffix}",
                CountryCode = "BA",
                IsEnabled = false
            });
            Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

            var updated = await anon.GetFromJsonAsync<GetCityByIdQueryDto>($"/Cities/{publicId1}");
            Assert.NotNull(updated);
            Assert.Equal($"AlphaUpdated-{uniqueSuffix}", updated.Name);
            Assert.False(updated.IsEnabled);

            // Delete & verify 404
            var deleteResponse = await admin.DeleteAsync($"/Cities/{publicId1}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            createdIds.Remove(publicId1);

            var afterDelete = await anon.GetAsync($"/Cities/{publicId1}");
            Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
        }
        finally
        {
            foreach (var id in createdIds)
                await admin.DeleteAsync($"/Cities/{id}");
        }
    }

    [Fact]
    public async Task Post_Cities_DuplicateNameAndCountry_ReturnsConflict()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var name = $"Tuzla-{Guid.NewGuid():N}";

        var first = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
        {
            Name = name,
            CountryCode = "BA"
        });
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var publicId = (await first.Content.ReadFromJsonAsync<CreateIdResponse>())!.PublicId;

        try
        {
            var duplicate = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
            {
                Name = name,
                CountryCode = "ba"
            });
            Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        }
        finally
        {
            await admin.DeleteAsync($"/Cities/{publicId}");
        }
    }

    [Fact]
    public async Task Post_Cities_InvalidCountryCode_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
        {
            Name = "Sarajevo",
            CountryCode = "123"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_CitiesLookup_FiltersEnabledAndSearch_Works()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anon = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var createdIds = new List<Guid>();

        try
        {
            var r1 = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
            {
                Name = $"LookupEnabled-{suffix}",
                CountryCode = "BA",
                IsEnabled = true
            });
            Assert.Equal(HttpStatusCode.Created, r1.StatusCode);
            createdIds.Add((await r1.Content.ReadFromJsonAsync<CreateIdResponse>())!.PublicId);

            var r2 = await admin.PostAsJsonAsync("/Cities", new CreateCityCommand
            {
                Name = $"LookupDisabled-{suffix}",
                CountryCode = "BA",
                IsEnabled = false
            });
            Assert.Equal(HttpStatusCode.Created, r2.StatusCode);
            createdIds.Add((await r2.Content.ReadFromJsonAsync<CreateIdResponse>())!.PublicId);

            var results = await anon.GetFromJsonAsync<List<LookupCitiesQueryDto>>(
                $"/Cities/lookup?search={suffix}&onlyEnabled=true&limit=5");

            Assert.NotNull(results);
            Assert.Single(results);
            Assert.Equal($"LookupEnabled-{suffix}", results[0].Name);
        }
        finally
        {
            foreach (var id in createdIds)
                await admin.DeleteAsync($"/Cities/{id}");
        }
    }
}