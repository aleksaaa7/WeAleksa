using Chat.Domain.Enums;

namespace Chat.Application.DTOs.Message;

public class MessageDto
{
    public Guid Id { get; set; }
    public Guid ChatRoomId { get; set; }
    public Guid SenderId { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public MessageType Type { get; set; }
    public string? Content { get; set; }
    public string? MediaUrl { get; set; }
    public int? DurationMs { get; set; }
    public DateTime CreatedAt { get; set; }
}