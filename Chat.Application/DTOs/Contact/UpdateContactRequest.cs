using Chat.Domain.Enums;

namespace Chat.Application.DTOs.Contact;

public class UpdateContactRequest
{
    public required ContactStatus Status { get; set; }
}