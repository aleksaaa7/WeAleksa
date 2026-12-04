namespace Chat.Application.Interfaces.Services;

public interface IPushService
{
    Task SendToUserAsync(Guid userId, string title, string body, string url);
}