using Chat.Domain.Enums;

namespace Chat.Application.DTOs.Chat;

public class ChatMemberDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public ChatMemberRole Role { get; set; }
}