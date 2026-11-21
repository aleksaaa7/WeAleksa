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
    Task UpdateAsync(Message message);
    Task SaveChangesAsync();
}