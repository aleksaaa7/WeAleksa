using Chat.Application.Interfaces.Repositories;
using Chat.Domain.Entities;
using Chat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repositories;

public class PushSubscriptionRepository : IPushSubscriptionRepository
{
    private readonly AppDbContext _context;

    public PushSubscriptionRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<UserPushSubscription?> GetByEndpointAsync(string endpoint)
    {
        return _context.PushSubscriptions.FirstOrDefaultAsync(p => p.Endpoint == endpoint);
    }

    public Task<List<UserPushSubscription>> GetByUserIdAsync(Guid userId)
    {
        return _context.PushSubscriptions.Where(p => p.UserId == userId).ToListAsync();
    }

    public async Task AddAsync(UserPushSubscription subscription)
    {
        await _context.PushSubscriptions.AddAsync(subscription);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(UserPushSubscription subscription)
    {
        _context.PushSubscriptions.Update(subscription);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(UserPushSubscription subscription)
    {
        _context.PushSubscriptions.Remove(subscription);
        await _context.SaveChangesAsync();
    }
}