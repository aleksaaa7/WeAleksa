using System.Net;
using System.Text.Json;
using Chat.Application.Interfaces.Repositories;
using Chat.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using WebPush;

namespace Chat.Infrastructure.Services;

public class PushService : IPushService
{
    private static readonly WebPushClient Client = new();

    private readonly VapidDetails _vapidDetails;
    private readonly IPushSubscriptionRepository _subscriptions;

    public PushService(IConfiguration configuration, IPushSubscriptionRepository subscriptions)
    {
        _subscriptions = subscriptions;
        _vapidDetails = new VapidDetails(
            configuration["Push:Subject"]!,
            configuration["Push:PublicKey"]!,
            configuration["Push:PrivateKey"]!
        );
    }

    public async Task SendToUserAsync(Guid userId, string title, string body, string url)
    {
        var devices = await _subscriptions.GetByUserIdAsync(userId);
        Console.WriteLine($"PUSH: {devices.Count} device(s) for user {userId}");
        var payload = JsonSerializer.Serialize(new { title, body, url });

        foreach (var device in devices)
        {
            var target = new PushSubscription(device.Endpoint, device.P256dh, device.Auth);

            try
            {
                await Client.SendNotificationAsync(target, payload, _vapidDetails);
            }
            catch (WebPushException ex) when (
                ex.StatusCode is HttpStatusCode.Gone or HttpStatusCode.NotFound)
            {
                await _subscriptions.RemoveAsync(device);
            }
        }
    }
}