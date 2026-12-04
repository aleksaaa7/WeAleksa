namespace Chat.Application.DTOs.Push;

public class SubscribePushRequest
{
    public required string Endpoint { get; set; }
    public required string P256dh { get; set; }
    public required string Auth { get; set; }
}