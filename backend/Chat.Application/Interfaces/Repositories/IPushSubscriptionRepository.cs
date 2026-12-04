using Chat.Domain.Entities;

namespace Chat.Application.Interfaces.Repositories;

public interface IPushSubscriptionRepository
{
    Task<UserPushSubscription?> GetByEndpointAsync(string endpoint);
    Task<List<UserPushSubscription>> GetByUserIdAsync(Guid userId);
    Task AddAsync(UserPushSubscription subscription);
    Task UpdateAsync(UserPushSubscription subscription);
    Task RemoveAsync(UserPushSubscription subscription);
}