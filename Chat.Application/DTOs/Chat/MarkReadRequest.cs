namespace Chat.Application.DTOs.Chat;

public class MarkReadRequest
{
    public required Guid MessageId { get; set; }
}