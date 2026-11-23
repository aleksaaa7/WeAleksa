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

    public async Task<ContactDto> AddContactAsync(Guid ownerId, AddContactRequest request)
    {
        var contactUser = await _userRepository.GetByUserNameAsync(request.UserName)
            ?? throw new NotFoundException($"User '{request.UserName}' not found");

        if (contactUser.Id == ownerId)
            throw new ValidationException("You cannot add yourself as a contact");

        if (await _contactRepository.ContactExistsAsync(ownerId, contactUser.Id))
            throw new ValidationException("Contact already exists");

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

    public async Task<ContactDto> UpdateContactAsync(Guid ownerId, Guid contactId, UpdateContactRequest request)
    {
        var contact = await _contactRepository.GetByIdAsync(contactId)
            ?? throw new NotFoundException("Contact not found");

        if (contact.OwnerId != ownerId)
            throw new UnauthorizedException("You cannot update this contact");

        await _contactRepository.UpdateStatusAsync(contactId, request.Status);

        var contactUser = await _userRepository.GetByIdAsync(contact.ContactUserId)
            ?? throw new NotFoundException("User not found");

        contact.Status = request.Status;
        return MapToDto(contact, contactUser);
    }

    public async Task<IEnumerable<ContactDto>> GetContactsAsync(Guid userId)
    {
        var contacts = await _contactRepository.GetUserContactsAsync(userId);
        var result = new List<ContactDto>();

        foreach (var contact in contacts)
        {
            var contactUser = await _userRepository.GetByIdAsync(contact.ContactUserId);
            if (contactUser != null)
                result.Add(MapToDto(contact, contactUser));
        }

        return result;
    }

    private static ContactDto MapToDto(Contact contact, User contactUser)
    {
        return new ContactDto
        {
            Id = contact.Id,
            ContactUserId = contactUser.Id,
            UserName = contactUser.UserName,
            DisplayName = contactUser.DisplayName,
            AvatarUrl = contactUser.AvatarUrl,
            Status = contact.Status
        };
    }
}