using Chat.Domain.Entities;

namespace Chat.Application.Interfaces.Repositories;

public interface IMessageRepository
{
    Task<Message?> GetByIdAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    Task<IEnumerable<Message>> GetChatMessagesAsync(
        Guid chatRoomId,
        Guid? beforeMessageId,
        int pageSize);
    Task AddAsync(Message message);
    Task<Dictionary<Guid, Message>> GetLastMessagesAsync(IEnumerable<Guid> chatRoomIds);
    Task UpdateAsync(Message message);
    Task<Dictionary<Guid, int>> GetUnreadCountsAsync(Guid userId, IEnumerable<Guid> chatRoomIds);
    Task SaveChangesAsync();
}