using Chat.Domain.Entities;

namespace Chat.Application.Interfaces.Repositories;

public interface IContactRepository
{
    Task<Contact?> GetByIdAsync(Guid id);
    Task<IEnumerable<Contact>> GetAcceptedContactsAsync(Guid userId);
    Task<IEnumerable<Contact>> GetIncomingRequestsAsync(Guid userId);
    Task<bool> ContactExistsAsync(Guid userA, Guid userB);
    Task AddAsync(Contact contact);
    Task RemoveAsync(Contact contact);
    Task SaveChangesAsync();
}