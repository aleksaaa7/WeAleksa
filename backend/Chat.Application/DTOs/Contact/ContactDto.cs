using Chat.Domain.Enums;

namespace Chat.Application.DTOs.Contact;

public class ContactDto
{
    public Guid Id { get; set; }
    public Guid ContactUserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public ContactStatus Status { get; set; }
}