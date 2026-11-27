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

    public async Task<IEnumerable<Message>> GetChatMessagesAsync(Guid chatRoomId, Guid? beforeMessageId, int pageSize)
    {
        var query = _context.Messages
            .Where(m => m.ChatRoomId == chatRoomId)
            .Include(m => m.Sender)
            .OrderByDescending(m => m.CreatedAt);

        if (beforeMessageId.HasValue)
        {
            var beforeMessage = await _context.Messages.FindAsync(beforeMessageId.Value);
            if (beforeMessage != null)
                query = (IOrderedQueryable<Message>)query.Where(m => m.CreatedAt < beforeMessage.CreatedAt);
        }

        return await query.Take(pageSize).ToListAsync();
    }

    public async Task AddAsync(Message message)
        => await _context.Messages.AddAsync(message);

    public async Task UpdateAsync(Message message)
        => _context.Messages.Update(message);

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}