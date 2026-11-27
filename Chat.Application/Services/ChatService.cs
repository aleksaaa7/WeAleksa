using Chat.Application.DTOs.Chat;
using Chat.Application.Exceptions;
using Chat.Application.Interfaces.Repositories;
using Chat.Domain.Entities;
using Chat.Domain.Enums;

namespace Chat.Application.Services;

public class ChatService
{
    private readonly IChatRoomRepository _chatRoomRepository;
    private readonly IUserRepository _userRepository;

    public ChatService(
        IChatRoomRepository chatRoomRepository,
        IUserRepository userRepository)
    {
        _chatRoomRepository = chatRoomRepository;
        _userRepository = userRepository;
    }

    public async Task<ChatRoomDto> CreateDirectChatAsync(Guid currentUserId, Guid otherUserId)
    {
        if (currentUserId == otherUserId)
            throw new ValidationException("You cannot chat with yourself");

        _ = await _userRepository.GetByIdAsync(otherUserId)
            ?? throw new NotFoundException("User not found");

        var existing = await _chatRoomRepository.GetDirectChatAsync(currentUserId, otherUserId);
        if (existing != null)
            return MapToDto(existing);

        var chatRoom = new ChatRoom
        {
            Id = Guid.NewGuid(),
            Type = ChatType.Direct,
            Title = string.Empty,
            CreatedAt = DateTime.UtcNow,
            Members = new List<ChatMember>
            {
                new() { Id = Guid.NewGuid(), UserId = currentUserId, Role = ChatMemberRole.Admin },
                new() { Id = Guid.NewGuid(), UserId = otherUserId, Role = ChatMemberRole.Member }
            }
        };

        await _chatRoomRepository.AddAsync(chatRoom);
        await _chatRoomRepository.SaveChangesAsync();

        return MapToDto(chatRoom);
    }

    public async Task<ChatRoomDto> CreateGroupChatAsync(Guid currentUserId, CreateChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ValidationException("Group chat must have a title");

        var memberIds = request.MemberIds
            .Where(id => id != currentUserId)
            .Distinct()
            .ToList();

        if (memberIds.Count < 2)
            throw new ValidationException("Group chat must have at least 2 other members");

        var members = new List<ChatMember>
        {
            new() { Id = Guid.NewGuid(), UserId = currentUserId, Role = ChatMemberRole.Don }
        };

        foreach (var memberId in memberIds)
        {
            _ = await _userRepository.GetByIdAsync(memberId)
                ?? throw new NotFoundException($"User {memberId} not found");

            members.Add(new ChatMember
            {
                Id = Guid.NewGuid(),
                UserId = memberId,
                Role = ChatMemberRole.Member
            });
        }

        var chatRoom = new ChatRoom
        {
            Id = Guid.NewGuid(),
            Type = ChatType.Group,
            Title = request.Title,
            CreatedAt = DateTime.UtcNow,
            Members = members
        };

        await _chatRoomRepository.AddAsync(chatRoom);
        await _chatRoomRepository.SaveChangesAsync();

        return MapToDto(chatRoom);
    }

    public async Task<IEnumerable<ChatRoomDto>> GetUserChatsAsync(Guid userId)
    {
        var chats = await _chatRoomRepository.GetUserChatsAsync(userId);
        return chats.Select(MapToDto);
    }

    private static ChatRoomDto MapToDto(ChatRoom chatRoom)
    {
        return new ChatRoomDto
        {
            Id = chatRoom.Id,
            Title = chatRoom.Title,
            Type = chatRoom.Type,
            MemberCount = chatRoom.Members.Count
        };
    }
}