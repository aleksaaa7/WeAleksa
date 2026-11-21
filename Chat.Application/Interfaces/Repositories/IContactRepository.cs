using Chat.Domain.Entities;
using Chat.Domain.Enums;

namespace Chat.Application.Interfaces.Repositories;

public interface IContactRepository
{
    Task<Contact?> GetByIdAsync(Guid id);
    Task<Contact?> GetContactAsync(Guid ownerId, Guid contactUserId);
    Task<IEnumerable<Contact>> GetUserContactsAsync(Guid userId);
    Task<bool> ContactExistsAsync(Guid ownerId, Guid contactUserId);
    Task AddAsync(Contact contact);
    Task UpdateStatusAsync(Guid id, ContactStatus status);
    Task SaveChangesAsync();
}