namespace Chat.Application.Interfaces.Services;

public interface IPushService
{
    Task SendAsync(
        string endpoint,
        string p256dh,
        string auth,
        string title,
        string body);

    Task SendToUserAsync(
        Guid userId,
        string title,
        string body);
}