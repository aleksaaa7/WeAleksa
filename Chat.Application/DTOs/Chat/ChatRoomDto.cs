using Chat.Domain.Enums;

namespace Chat.Application.DTOs.Chat;

public class ChatRoomDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public ChatType Type { get; set; }
    public int MemberCount { get; set; }
    public string? LastMessageContent { get; set; }
    public DateTime? LastMessageAt { get; set; }
    public int UnreadCount { get; set; }
}