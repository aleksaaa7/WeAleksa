using Chat.Domain.Enums;

namespace Chat.Domain.Entities;

public class ChatMember
{
    public Guid Id { get; set; }

    public Guid ChatId { get; set; }
    public ChatRoom Chat { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public ChatMemberRole Role { get; set; }
    public Guid? LastReadMessageId { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}