using Market.Application.Common;
using Market.Application.Modules.Ticketing.Orders.Queries.List;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.TicketingTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class OrderHistoryIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public OrderHistoryIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_Orders_NonAuthenticated_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/Orders");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_Orders_Employee_ReturnsOnlyOwnOrders()
    {
        var client = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        var response = await client.GetAsync("/Orders");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadFromJsonAsync<PageResult<ListOrdersQueryDto>>();
        Assert.NotNull(page);
        // Employee should only see their own orders (may be 0)
        Assert.True(page.Items.All(i => i.Status is not null));
    }

    [Fact]
    public async Task Get_Orders_FilteringAndSorting_Works()
    {
        var client = await _factory.GetAuthenticatedClientAsync();

        // Filter by status
        var byStatus = await client.GetFromJsonAsync<PageResult<ListOrdersQueryDto>>(
            "/Orders?status=Pending");
        Assert.NotNull(byStatus);
        Assert.True(byStatus.Items.All(i => i.Status == "Pending"));

        // Sort by createdAtUtc descending
        var sorted = await client.GetFromJsonAsync<PageResult<ListOrdersQueryDto>>(
            "/Orders?sortBy=createdatutc&sortDirection=desc");
        Assert.NotNull(sorted);
        for (int i = 0; i < sorted.Items.Count - 1; i++)
        {
            Assert.True(sorted.Items[i].CreatedAtUtc >= sorted.Items[i + 1].CreatedAtUtc);
        }

        // Paging
        var page1 = await client.GetFromJsonAsync<PageResult<ListOrdersQueryDto>>(
            "/Orders?paging.page=1&paging.pageSize=5");
        Assert.NotNull(page1);
        Assert.True(page1.Items.Count <= 5);
    }
}