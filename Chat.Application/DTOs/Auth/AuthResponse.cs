namespace Chat.Application.DTOs.Auth;

public class AuthResponse
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
    public required string UserName { get; set; }
    public required string DisplayName { get; set; }
}