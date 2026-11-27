using Chat.Application.Interfaces.Repositories;
using Chat.Domain.Entities;
using Chat.Domain.Enums;
using Chat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repositories;

public class ContactRepository : IContactRepository
{
    private readonly AppDbContext _context;

    public ContactRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Contact?> GetByIdAsync(Guid id)
        => await _context.Contacts
            .Include(c => c.ContactUser)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Contact?> GetContactAsync(Guid ownerId, Guid contactUserId)
        => await _context.Contacts
            .Include(c => c.ContactUser)
            .FirstOrDefaultAsync(c => c.OwnerId == ownerId && c.ContactUserId == contactUserId);

    public async Task<IEnumerable<Contact>> GetUserContactsAsync(Guid userId)
        => await _context.Contacts
            .Include(c => c.ContactUser)
            .Where(c => c.OwnerId == userId)
            .ToListAsync();

    public async Task<bool> ContactExistsAsync(Guid ownerId, Guid contactUserId)
        => await _context.Contacts
            .AnyAsync(c => c.OwnerId == ownerId && c.ContactUserId == contactUserId);

    public async Task AddAsync(Contact contact)
        => await _context.Contacts.AddAsync(contact);

    public async Task UpdateStatusAsync(Guid id, ContactStatus status)
    {
        var contact = await _context.Contacts.FindAsync(id);
        if (contact != null)
        {
            contact.Status = status;
            _context.Contacts.Update(contact);
        }
    }

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}