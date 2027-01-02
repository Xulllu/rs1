using Market.Application.Common;
using Market.Application.Modules.System.Notifications.Commands.Create;
using Market.Application.Modules.System.Notifications.Queries.GetById;
using Market.Application.Modules.System.Notifications.Queries.List;
using Market.Domain.Enums;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.SystemTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class NotificationsIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public NotificationsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private sealed record CreateIdResponse(Guid PublicId);

    [Fact]
    public async Task Get_Notifications_Anonymous_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Notifications");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Notifications_Admin_FullCrudAndReadUnread_Works()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anon = _factory.CreateClient();
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..6];
        var createdIds = new List<Guid>();

        try
        {
            // Create notification for admin (UserId = 1)
            var createResponse = await admin.PostAsJsonAsync("/Notifications", new CreateNotificationCommand
            {
                UserId = 1,
                Type = NotificationType.EventReminder,
                Title = $"Reminder {uniqueSuffix}",
                Message = $"Test message {uniqueSuffix}"
            });
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
            var publicId = (await createResponse.Content.ReadFromJsonAsync<CreateIdResponse>())!.PublicId;
            createdIds.Add(publicId);

            // GetById as admin
            var fetched = await admin.GetFromJsonAsync<GetNotificationByIdQueryDto>($"/Notifications/{publicId}");
            Assert.NotNull(fetched);
            Assert.Equal($"Reminder {uniqueSuffix}", fetched.Title);
            Assert.False(fetched.IsRead);

            // List - should include the new notification
            var list = await admin.GetFromJsonAsync<PageResult<ListNotificationsQueryDto>>("/Notifications");
            Assert.NotNull(list);
            Assert.True(list.TotalItems >= 1);
            Assert.Contains(list.Items, x => x.PublicId == publicId);

            // Filter only unread
            var unread = await admin.GetFromJsonAsync<PageResult<ListNotificationsQueryDto>>(
                "/Notifications?onlyUnread=true");
            Assert.NotNull(unread);
            Assert.Contains(unread.Items, x => x.PublicId == publicId);

            // Mark as read
            var markRead = await admin.PostAsync($"/Notifications/{publicId}/read", null);
            Assert.Equal(HttpStatusCode.NoContent, markRead.StatusCode);

            var afterRead = await admin.GetFromJsonAsync<GetNotificationByIdQueryDto>($"/Notifications/{publicId}");
            Assert.NotNull(afterRead);
            Assert.True(afterRead.IsRead);
            Assert.NotNull(afterRead.ReadAtUtc);

            // Create another unread notification, then mark all read
            var create2 = await admin.PostAsJsonAsync("/Notifications", new CreateNotificationCommand
            {
                UserId = 1,
                Type = NotificationType.System,
                Title = $"Second {uniqueSuffix}",
                Message = "Second message"
            });
            var publicId2 = (await create2.Content.ReadFromJsonAsync<CreateIdResponse>())!.PublicId;
            createdIds.Add(publicId2);

            var markAllRead = await admin.PostAsync("/Notifications/read-all", null);
            Assert.Equal(HttpStatusCode.OK, markAllRead.StatusCode);
            var count = await markAllRead.Content.ReadFromJsonAsync<int>();
            Assert.True(count >= 1);

            // Delete first notification
            var deleteResponse = await admin.DeleteAsync($"/Notifications/{publicId}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            createdIds.Remove(publicId);

            var afterDelete = await admin.GetAsync($"/Notifications/{publicId}");
            Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
        }
        finally
        {
            foreach (var notificationId in createdIds)
                await admin.DeleteAsync($"/Notifications/{notificationId}");
        }
    }

    [Fact]
    public async Task Get_Notifications_NotOwner_Returns404()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        // Create a notification for user 1, then try to get it as a different user
        // We need to create as admin (UserId=1), then switch to employee
        var createResponse = await admin.PostAsJsonAsync("/Notifications", new CreateNotificationCommand
        {
            UserId = 1,
            Type = NotificationType.System,
            Title = "Private",
            Message = "Private message"
        });
        var publicId = (await createResponse.Content.ReadFromJsonAsync<CreateIdResponse>())!.PublicId;

        try
        {
            var employee = await _factory.GetAuthenticatedClientAsync(
                CustomWebApplicationFactory<Program>.EmployeeEmail,
                CustomWebApplicationFactory<Program>.EmployeePassword);

            var response = await employee.GetAsync($"/Notifications/{publicId}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
        finally
        {
            await admin.DeleteAsync($"/Notifications/{publicId}");
        }
    }
}