using Chat.Application.DTOs.Auth;
using Chat.Application.Exceptions;
using Chat.Application.Interfaces.Repositories;
using Chat.Application.Interfaces.Services;
using Chat.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace Chat.Application.Services;

public class AuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITokenService tokenService,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var inviteCode = _configuration["Auth:InviteCode"];
        if (string.IsNullOrEmpty(inviteCode) || request.InviteCode != inviteCode)
            throw new UnauthorizedException("Invalid invite code");

        if (request.Password.Length < 8)
            throw new ValidationException("Password must be at least 8 characters");

        if (await _userRepository.UserNameExistsAsync(request.UserName))
            throw new ValidationException("Username is already taken");

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = request.UserName,
            NormalizedUserName = request.UserName.ToUpperInvariant(),
            DisplayName = request.DisplayName,
            SecurityStamp = Guid.NewGuid().ToString(),
            PasswordHash = string.Empty
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return await CreateResponseAsync(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByUserNameAsync(request.UserName)
            ?? throw new UnauthorizedException("Invalid username or password");

        var result = _passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash!, request.Password);

        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedException("Invalid username or password");

        return await CreateResponseAsync(user);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshRequest request)
    {
        var hash = _tokenService.HashToken(request.RefreshToken);

        var stored = await _refreshTokenRepository.GetByHashAsync(hash)
            ?? throw new UnauthorizedException("Invalid refresh token");

        if (!stored.IsActive)
            throw new UnauthorizedException("Refresh token expired or revoked");

        // Each refresh token works only once: revoke it, then issue a new pair.
        // The revoke is saved together with the new token inside CreateResponseAsync.
        stored.RevokedAt = DateTime.UtcNow;

        return await CreateResponseAsync(stored.User);
    }

    private async Task<AuthResponse> CreateResponseAsync(User user)
    {
        var rawRefreshToken = _tokenService.GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = _tokenService.HashToken(rawRefreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        };

        await _refreshTokenRepository.AddAsync(refreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = _tokenService.GenerateAccessToken(user),
            RefreshToken = rawRefreshToken,
            UserName = user.UserName!,
            DisplayName = user.DisplayName
        };
    }
}