using Microsoft.AspNetCore.Identity;

namespace Chat.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public required string DisplayName { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Contact> Contacts { get; set; } = new List<Contact>();
    public ICollection<ChatMember> ChatMemberships { get; set; } = new List<ChatMember>();
}