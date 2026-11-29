using Chat.Domain.Enums;

namespace Chat.Application.DTOs.Message;

public class SendMessageRequest
{
    public required Guid ChatRoomId { get; set; }
    public MessageType Type { get; set; }
    public string? Content { get; set; }
    public string? MediaId { get; set; }
    public int? DurationMs { get; set; }
}