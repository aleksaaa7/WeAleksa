namespace Chat.Application.DTOs.Auth;

public class RegisterRequest
{
    public required string UserName { get; set; }
    public required string Password { get; set; }
    public required string DisplayName { get; set; }
    public required string InviteCode { get; set; }
}