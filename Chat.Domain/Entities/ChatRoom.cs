namespace Chat.Domain.Entities;

using Chat.Domain.Enums;

public class ChatRoom
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public ChatType Type { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ChatMember> Members { get; set; } = new List<ChatMember>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}