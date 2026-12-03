using Chat.Application.Interfaces.Repositories;
using Chat.Domain.Entities;
using Chat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repositories;

public class ChatRoomRepository : IChatRoomRepository
{
    private readonly AppDbContext _context;

    public ChatRoomRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ChatRoom?> GetByIdAsync(Guid id)
        => await _context.ChatRooms
            .Include(c => c.Members)
                .ThenInclude(m => m.User)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IEnumerable<ChatRoom>> GetUserChatsAsync(Guid userId)
        => await _context.ChatRooms
            .AsNoTracking()
            .Include(c => c.Members)
                .ThenInclude(m => m.User)
            .Where(c => c.Members.Any(m => m.UserId == userId))
            .ToListAsync();

    public async Task<ChatRoom?> GetDirectChatAsync(Guid userId1, Guid userId2)
        => await _context.ChatRooms
            .Include(c => c.Members)
                .ThenInclude(m => m.User)
            .Where(c => c.Type == Domain.Enums.ChatType.Direct)
            .Where(c => c.Members.Any(m => m.UserId == userId1))
            .Where(c => c.Members.Any(m => m.UserId == userId2))
            .FirstOrDefaultAsync();

    public async Task<bool> IsMemberAsync(Guid chatRoomId, Guid userId)
        => await _context.ChatMembers
            .AnyAsync(m => m.ChatId == chatRoomId && m.UserId == userId);

    public async Task AddAsync(ChatRoom chatRoom)
        => await _context.ChatRooms.AddAsync(chatRoom);

    public Task UpdateAsync(ChatRoom chatRoom)
    {
        _context.ChatRooms.Update(chatRoom);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
    public async Task<ChatMember?> GetMemberAsync(Guid chatRoomId, Guid userId)
    => await _context.ChatMembers
        .FirstOrDefaultAsync(m => m.ChatId == chatRoomId && m.UserId == userId);
    public async Task AddMemberAsync(ChatMember member)
    => await _context.ChatMembers.AddAsync(member);

    public Task RemoveMemberAsync(ChatMember member)
    {
        _context.ChatMembers.Remove(member);
        return Task.CompletedTask;
    }
}