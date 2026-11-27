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
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepository,
        ITokenService tokenService,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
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

        return CreateResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByUserNameAsync(request.UserName)
            ?? throw new UnauthorizedException("Invalid username or password");

        var result = _passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash!, request.Password);

        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedException("Invalid username or password");

        return CreateResponse(user);
    }

    private AuthResponse CreateResponse(User user) => new()
    {
        AccessToken = _tokenService.GenerateAccessToken(user),
        RefreshToken = _tokenService.GenerateRefreshToken(),
        UserName = user.UserName!,
        DisplayName = user.DisplayName
    };
}