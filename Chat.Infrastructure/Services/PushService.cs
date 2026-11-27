using Chat.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using WebPush;

namespace Chat.Infrastructure.Services;

public class PushService : IPushService
{
    private readonly VapidDetails _vapidDetails;

    public PushService(IConfiguration configuration)
    {
        _vapidDetails = new VapidDetails(
            configuration["Push:Subject"]!,
            configuration["Push:PublicKey"]!,
            configuration["Push:PrivateKey"]!
        );
    }

    public async Task SendAsync(string endpoint, string p256dh, string auth, string title, string body)
    {
        var subscription = new PushSubscription(endpoint, p256dh, auth);
        var payload = System.Text.Json.JsonSerializer.Serialize(new { title, body });

        var client = new WebPushClient();
        await client.SendNotificationAsync(subscription, payload, _vapidDetails);
    }

    public async Task SendToUserAsync(Guid userId, string title, string body)
    {
       
        await Task.CompletedTask;
    } //laterrr
}