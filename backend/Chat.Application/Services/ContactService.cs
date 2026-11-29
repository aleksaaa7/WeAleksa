using Chat.Application.DTOs.Contact;
using Chat.Application.Exceptions;
using Chat.Application.Interfaces.Repositories;
using Chat.Domain.Entities;
using Chat.Domain.Enums;

namespace Chat.Application.Services;

public class ContactService
{
    private readonly IContactRepository _contactRepository;
    private readonly IUserRepository _userRepository;

    public ContactService(
        IContactRepository contactRepository,
        IUserRepository userRepository)
    {
        _contactRepository = contactRepository;
        _userRepository = userRepository;
    }

    public async Task<ContactDto> SendRequestAsync(Guid ownerId, AddContactRequest request)
    {
        var contactUser = await _userRepository.GetByUserNameAsync(request.UserName)
            ?? throw new NotFoundException($"User '{request.UserName}' not found");

        if (contactUser.Id == ownerId)
            throw new ValidationException("You cannot add yourself as a contact");

        if (await _contactRepository.ContactExistsAsync(ownerId, contactUser.Id))
            throw new ValidationException("Request already sent or you are already contacts");

        var contact = new Contact
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            ContactUserId = contactUser.Id,
            Status = ContactStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _contactRepository.AddAsync(contact);
        await _contactRepository.SaveChangesAsync();

        return MapToDto(contact, contactUser);
    }

    public async Task<IEnumerable<ContactDto>> GetContactsAsync(Guid userId)
    {
        var contacts = await _contactRepository.GetAcceptedContactsAsync(userId);
        return contacts.Select(c => MapToDto(c, userId));
    }

    public async Task<IEnumerable<ContactDto>> GetIncomingRequestsAsync(Guid userId)
    {
        var requests = await _contactRepository.GetIncomingRequestsAsync(userId);
        return requests.Select(c => MapToDto(c, userId));
    }

    public async Task<ContactDto> AcceptRequestAsync(Guid userId, Guid contactId)
    {
        var contact = await _contactRepository.GetByIdAsync(contactId)
            ?? throw new NotFoundException("Contact request not found");

        if (contact.ContactUserId != userId)
            throw new UnauthorizedException("Only the receiver can accept this request");

        if (contact.Status != ContactStatus.Pending)
            throw new ValidationException("Request is not pending");

        contact.Status = ContactStatus.Accepted;
        await _contactRepository.SaveChangesAsync();

        return MapToDto(contact, userId);
    }

    public async Task RemoveContactAsync(Guid userId, Guid contactId)
    {
        var contact = await _contactRepository.GetByIdAsync(contactId)
            ?? throw new NotFoundException("Contact not found");

        if (contact.OwnerId != userId && contact.ContactUserId != userId)
            throw new UnauthorizedException("You cannot remove this contact");

        await _contactRepository.RemoveAsync(contact);
        await _contactRepository.SaveChangesAsync();
    }

  
    private static ContactDto MapToDto(Contact contact, User otherUser)
    {
        return new ContactDto
        {
            Id = contact.Id,
            ContactUserId = otherUser.Id,
            UserName = otherUser.UserName ?? string.Empty,
            DisplayName = otherUser.DisplayName,
            AvatarUrl = otherUser.AvatarUrl,
            Status = contact.Status
        };
    }

    
    private static ContactDto MapToDto(Contact contact, Guid currentUserId)
    {
        var other = contact.OwnerId == currentUserId ? contact.ContactUser : contact.Owner;
        return MapToDto(contact, other);
    }
}