using Chat.Domain.Enums;

namespace Chat.Application.DTOs.Chat;

public class CreateChatRequest
{
    public ChatType Type { get; set; }
    public string? Title { get; set; }
    public required List<Guid> MemberIds { get; set; }
}