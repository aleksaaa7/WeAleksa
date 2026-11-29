using Chat.Domain.Entities;
using System.Security.Claims;

namespace Chat.Application.Interfaces.Services;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken(); //
    ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    string HashToken(string token);
}