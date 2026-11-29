namespace Chat.Domain.Entities;

using Chat.Domain.Enums;

public class Contact
{
    public Guid Id { get; set; }

    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    public Guid ContactUserId { get; set; }
    public User ContactUser { get; set; } = null!;

    public ContactStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}