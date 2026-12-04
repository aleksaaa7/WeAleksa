using Chat.Domain.Enums;

namespace Chat.Application.DTOs.Media;

public class MediaUploadResponse
{
    public string MediaId { get; set; } = string.Empty;
    public MessageType Type { get; set; }
}