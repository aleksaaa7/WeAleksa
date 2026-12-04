using Chat.Application.DTOs.Push;
using Chat.Application.Exceptions;
using Chat.Application.Interfaces.Repositories;
using Chat.Domain.Entities;

namespace Chat.Application.Services;

public class PushSubscriptionService
{
    private readonly IPushSubscriptionRepository _subscriptions;

    public PushSubscriptionService(IPushSubscriptionRepository subscriptions)
    {
        _subscriptions = subscriptions;
    }

    public async Task SubscribeAsync(Guid userId, SubscribePushRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Endpoint) ||
            string.IsNullOrWhiteSpace(request.P256dh) ||
            string.IsNullOrWhiteSpace(request.Auth))
        {
            throw new ValidationException("Invalid push subscription");
        }

        var existing = await _subscriptions.GetByEndpointAsync(request.Endpoint);

        if (existing != null)
        {
            existing.UserId = userId;
            existing.P256dh = request.P256dh;
            existing.Auth = request.Auth;
            await _subscriptions.UpdateAsync(existing);
            return;
        }

        await _subscriptions.AddAsync(new UserPushSubscription
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Endpoint = request.Endpoint,
            P256dh = request.P256dh,
            Auth = request.Auth,
            CreatedAt = DateTime.UtcNow
        });
    }

    public async Task UnsubscribeAsync(Guid userId, string endpoint)
    {
        var existing = await _subscriptions.GetByEndpointAsync(endpoint);

        if (existing == null || existing.UserId != userId)
            return;

        await _subscriptions.RemoveAsync(existing);
    }
}