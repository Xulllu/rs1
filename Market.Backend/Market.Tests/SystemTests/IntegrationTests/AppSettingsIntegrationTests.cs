using Market.Application.Modules.System.AppSettings.Commands.Update;
using Market.Application.Modules.System.AppSettings.Queries.Get;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.SystemTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class AppSettingsIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public AppSettingsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Put_AppSettings_InvalidValues_ReturnsBadRequest()
    {
        var client = await _factory.GetAuthenticatedClientAsync();

        var response = await client.PutAsJsonAsync("/AppSettings", new UpdateAppSettingsCommand
        {
            RefundDeadlineHoursBeforeEvent = -5,
            ReminderLeadTimeHours = 0,
            MaxTicketsPerOrder = 100,
            PlatformFeePercent = 50m
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_AppSettings_Anonymous_ReturnsSeededDefaults()
    {
        var client = _factory.CreateClient();

        var dto = await client.GetFromJsonAsync<GetAppSettingsQueryDto>("/AppSettings");

        Assert.NotNull(dto);
        Assert.Equal(24, dto.RefundDeadlineHoursBeforeEvent);
        Assert.Equal(24, dto.ReminderLeadTimeHours);
        Assert.Equal(10, dto.MaxTicketsPerOrder);
        Assert.Equal(3.00m, dto.PlatformFeePercent);
    }

    [Fact]
    public async Task Put_AppSettings_NonAdmin_ReturnsForbidden()
    {
        var client = await _factory.GetAuthenticatedClientAsync(
            CustomWebApplicationFactory<Program>.EmployeeEmail,
            CustomWebApplicationFactory<Program>.EmployeePassword);

        var response = await client.PutAsJsonAsync("/AppSettings", new UpdateAppSettingsCommand
        {
            RefundDeadlineHoursBeforeEvent = 48,
            ReminderLeadTimeHours = 12,
            MaxTicketsPerOrder = 8,
            PlatformFeePercent = 3.00m
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Put_AppSettings_Admin_UpdatesAndPersistsValues()
    {
        var client = await _factory.GetAuthenticatedClientAsync();

        try
        {
            var updateResponse = await client.PutAsJsonAsync("/AppSettings", new UpdateAppSettingsCommand
            {
                RefundDeadlineHoursBeforeEvent = 48,
                ReminderLeadTimeHours = 12,
                MaxTicketsPerOrder = 6,
                PlatformFeePercent = 4.50m
            });

            Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

            var dto = await client.GetFromJsonAsync<GetAppSettingsQueryDto>("/AppSettings");
            Assert.NotNull(dto);
            Assert.Equal(48, dto.RefundDeadlineHoursBeforeEvent);
            Assert.Equal(12, dto.ReminderLeadTimeHours);
            Assert.Equal(6, dto.MaxTicketsPerOrder);
            Assert.Equal(4.50m, dto.PlatformFeePercent);
        }
        finally
        {
            await client.PutAsJsonAsync("/AppSettings", new UpdateAppSettingsCommand
            {
                RefundDeadlineHoursBeforeEvent = 24,
                ReminderLeadTimeHours = 24,
                MaxTicketsPerOrder = 10,
                PlatformFeePercent = 3.00m
            });
        }
    }
}