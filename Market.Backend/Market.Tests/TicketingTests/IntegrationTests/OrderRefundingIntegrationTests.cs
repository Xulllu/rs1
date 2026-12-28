using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.TicketingTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class OrderRefundIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public OrderRefundIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_Orders_Refund_NonAuthenticated_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsync("/Orders/refund?publicId=00000000-0000-0000-0000-000000000000", null);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_Orders_Refund_UnknownOrder_Returns404()
    {
        var client = await _factory.GetAuthenticatedClientAsync();
        var response = await client.PostAsync("/Orders/refund?publicId=00000000-0000-0000-0000-000000000000", null);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}