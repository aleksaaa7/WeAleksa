using Chat.Application.Interfaces.Repositories;
using Chat.Domain.Entities;
using Chat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly AppDbContext _context;

    public MessageRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Message?> GetByIdAsync(Guid id)
        => await _context.Messages.FindAsync(id);

    public async Task<bool> ExistsAsync(Guid id)
        => await _context.Messages.AnyAsync(m => m.Id == id);

    public async Task<IEnumerable<Message>> GetChatMessagesAsync(
        Guid chatRoomId, Guid? beforeMessageId, int pageSize)
    {
        var query = _context.Messages
            .AsNoTracking()
            .Include(m => m.Sender)
            .Where(m => m.ChatRoomId == chatRoomId);

        if (beforeMessageId.HasValue)
        {
            var beforeCreatedAt = await _context.Messages
                .Where(m => m.Id == beforeMessageId.Value && m.ChatRoomId == chatRoomId)
                .Select(m => (DateTime?)m.CreatedAt)
                .FirstOrDefaultAsync();

            if (beforeCreatedAt.HasValue)
                query = query.Where(m => m.CreatedAt < beforeCreatedAt.Value);
        }

        return await query
            .OrderByDescending(m => m.CreatedAt)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Dictionary<Guid, Message>> GetLastMessagesAsync(IEnumerable<Guid> chatRoomIds)
    {
        var ids = chatRoomIds.ToList();

        var messages = await _context.Messages
            .AsNoTracking()
            .Where(m => ids.Contains(m.ChatRoomId))
            .GroupBy(m => m.ChatRoomId)
            .Select(g => g.OrderByDescending(m => m.CreatedAt).First())
            .ToListAsync();

        return messages.ToDictionary(m => m.ChatRoomId);
    }

    public async Task AddAsync(Message message)
        => await _context.Messages.AddAsync(message);

    public Task UpdateAsync(Message message)
    {
        _context.Messages.Update(message);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}