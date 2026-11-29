using Chat.Domain.Enums;

namespace Chat.Domain.Entities;

public class Message
{
    public Guid Id { get; set; }
    public Guid ChatRoomId { get; set; }
    public ChatRoom ChatRoom { get; set; } = null!;

    public Guid SenderId { get; set; }
    public User Sender { get; set; } = null!;

    public MessageType Type { get; set; }
    public string? Content { get; set; }      
    public string? IV { get; set; }           
    public string? MediaId { get; set; }      
    public int? DurationMs { get; set; }      

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MessageReceipt> Receipts { get; set; } = new List<MessageReceipt>();
}