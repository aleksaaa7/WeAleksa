using Chat.Domain.Entities;

namespace Chat.Application.Interfaces.Repositories;

public interface IChatRoomRepository
{
    Task<ChatRoom?> GetByIdAsync(Guid id);
    Task<IEnumerable<ChatRoom>> GetUserChatsAsync(Guid userId);
    Task<ChatRoom?> GetDirectChatAsync(Guid userId1, Guid userId2);
    Task<bool> IsMemberAsync(Guid chatRoomId, Guid userId);
    Task AddAsync(ChatRoom chatRoom);
    Task UpdateAsync(ChatRoom chatRoom);
    Task SaveChangesAsync();
    Task<ChatMember?> GetMemberAsync(Guid chatRoomId, Guid userId);
    Task AddMemberAsync(ChatMember member);
    Task RemoveMemberAsync(ChatMember member);
}