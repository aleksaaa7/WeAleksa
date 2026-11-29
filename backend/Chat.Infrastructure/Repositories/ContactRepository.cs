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
            .Include(c => c.Owner)
            .Include(c => c.ContactUser)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IEnumerable<Contact>> GetAcceptedContactsAsync(Guid userId)
        => await _context.Contacts
            .AsNoTracking()
            .Include(c => c.Owner)
            .Include(c => c.ContactUser)
            .Where(c => (c.OwnerId == userId || c.ContactUserId == userId)
                        && c.Status == ContactStatus.Accepted)
            .ToListAsync();

    public async Task<IEnumerable<Contact>> GetIncomingRequestsAsync(Guid userId)
        => await _context.Contacts
            .AsNoTracking()
            .Include(c => c.Owner)
            .Include(c => c.ContactUser)
            .Where(c => c.ContactUserId == userId
                        && c.Status == ContactStatus.Pending)
            .ToListAsync();

    public async Task<bool> ContactExistsAsync(Guid userA, Guid userB)
        => await _context.Contacts
            .AnyAsync(c => (c.OwnerId == userA && c.ContactUserId == userB)
                        || (c.OwnerId == userB && c.ContactUserId == userA));

    public async Task AddAsync(Contact contact)
        => await _context.Contacts.AddAsync(contact);

    public Task RemoveAsync(Contact contact)
    {
        _context.Contacts.Remove(contact);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}