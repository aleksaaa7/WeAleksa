using Chat.Application.DTOs.Chat;
using Chat.Application.Exceptions;
using Chat.Application.Interfaces.Repositories;
using Chat.Application.Interfaces.Services;
using Chat.Domain.Entities;
using Chat.Domain.Enums;

namespace Chat.Application.Services;

public class ChatService
{
    private readonly IChatRoomRepository _chatRoomRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly IEncryptionService _encryptionService;

    public ChatService(
        IChatRoomRepository chatRoomRepository,
        IUserRepository userRepository,
        IMessageRepository messageRepository,
        IEncryptionService encryptionService)
    {
        _chatRoomRepository = chatRoomRepository;
        _userRepository = userRepository;
        _messageRepository = messageRepository;
        _encryptionService = encryptionService;
    }

    public async Task<ChatRoomDto> CreateDirectChatAsync(Guid currentUserId, Guid otherUserId)
    {
        if (currentUserId == otherUserId)
            throw new ValidationException("You cannot chat with yourself");

        var otherUser = await _userRepository.GetByIdAsync(otherUserId)
            ?? throw new NotFoundException("User not found");

        var existing = await _chatRoomRepository.GetDirectChatAsync(currentUserId, otherUserId);
        if (existing != null)
            return MapToDto(existing, currentUserId);

        var chatRoom = new ChatRoom
        {
            Id = Guid.NewGuid(),
            Type = ChatType.Direct,
            Title = string.Empty,
            CreatedAt = DateTime.UtcNow,
            Members = new List<ChatMember>
            {
                new() { Id = Guid.NewGuid(), UserId = currentUserId, Role = ChatMemberRole.Admin },
                new() { Id = Guid.NewGuid(), UserId = otherUserId, Role = ChatMemberRole.Member, User = otherUser }
            }
        };

        await _chatRoomRepository.AddAsync(chatRoom);
        await _chatRoomRepository.SaveChangesAsync();

        return MapToDto(chatRoom, currentUserId);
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

        return MapToDto(chatRoom, currentUserId);
    }

    public async Task<IEnumerable<ChatRoomDto>> GetUserChatsAsync(Guid userId)
    {
        var chats = (await _chatRoomRepository.GetUserChatsAsync(userId)).ToList();
        var chatIds = chats.Select(c => c.Id).ToList();

        var lastMessages = await _messageRepository.GetLastMessagesAsync(chatIds);
        var unreadCounts = await _messageRepository.GetUnreadCountsAsync(userId, chatIds);

        return chats
            .Select(chat =>
            {
                var dto = MapToDto(chat, userId);
                dto.UnreadCount = unreadCounts.TryGetValue(chat.Id, out var unread) ? unread : 0;

                if (lastMessages.TryGetValue(chat.Id, out var last))
                {
                    dto.LastMessageAt = last.CreatedAt;
                    dto.LastMessageContent = last.Type == MessageType.Text && last.Content != null
                        ? _encryptionService.Decrypt(last.Content, last.IV!)
                        : "[media]";
                }

                return dto;
            })
            .OrderByDescending(d => d.LastMessageAt ?? DateTime.MinValue);
    }

    private static ChatRoomDto MapToDto(ChatRoom chatRoom, Guid currentUserId)
    {
        var title = chatRoom.Title;

        if (chatRoom.Type == ChatType.Direct)
        {
            var other = chatRoom.Members.FirstOrDefault(m => m.UserId != currentUserId);
            title = other?.User?.DisplayName ?? string.Empty;
        }

        return new ChatRoomDto
        {
            Id = chatRoom.Id,
            Title = title,
            Type = chatRoom.Type,
            MemberCount = chatRoom.Members.Count
        };
    }
    public async Task MarkAsReadAsync(Guid userId, Guid chatRoomId, Guid messageId)
    {
        var member = await _chatRoomRepository.GetMemberAsync(chatRoomId, userId)
            ?? throw new UnauthorizedException("You are not a member of this chat");

        var message = await _messageRepository.GetByIdAsync(messageId)
            ?? throw new NotFoundException("Message not found");

        if (message.ChatRoomId != chatRoomId)
            throw new ValidationException("Message does not belong to this chat");

        if (member.LastReadMessageId.HasValue)
        {
            var lastRead = await _messageRepository.GetByIdAsync(member.LastReadMessageId.Value);
            if (lastRead != null && lastRead.CreatedAt >= message.CreatedAt)
                return;
        }

        member.LastReadMessageId = messageId;
        await _chatRoomRepository.SaveChangesAsync();
    }
    private static ChatMemberDto MapMember(ChatMember member) => new()
    {
        UserId = member.UserId,
        UserName = member.User.UserName ?? string.Empty,
        DisplayName = member.User.DisplayName,
        AvatarUrl = member.User.AvatarUrl,
        Role = member.Role
    };

    private async Task<ChatRoom> GetGroupForDonAsync(Guid currentUserId, Guid chatId)
    {
        var chat = await _chatRoomRepository.GetByIdAsync(chatId)
            ?? throw new NotFoundException("Chat not found");

        if (chat.Type != ChatType.Group)
            throw new ValidationException("This is not a group chat");

        var me = chat.Members.FirstOrDefault(m => m.UserId == currentUserId)
            ?? throw new ForbiddenException("You are not a member of this chat");

        if (me.Role != ChatMemberRole.Don)
            throw new ForbiddenException("Only the group owner can do this");

        return chat;
    }

    public async Task<IEnumerable<ChatMemberDto>> GetMembersAsync(Guid currentUserId, Guid chatId)
    {
        var chat = await _chatRoomRepository.GetByIdAsync(chatId)
            ?? throw new NotFoundException("Chat not found");

        if (!chat.Members.Any(m => m.UserId == currentUserId))
            throw new ForbiddenException("You are not a member of this chat");

        return chat.Members
            .Select(MapMember)
            .OrderByDescending(m => m.Role == ChatMemberRole.Don)
            .ThenBy(m => m.DisplayName)
            .ToList();
    }

    public async Task<ChatMemberDto> AddMemberAsync(Guid currentUserId, Guid chatId, Guid newUserId)
    {
        var chat = await GetGroupForDonAsync(currentUserId, chatId);

        if (chat.Members.Any(m => m.UserId == newUserId))
            throw new ValidationException("User is already a member");

        var user = await _userRepository.GetByIdAsync(newUserId)
            ?? throw new NotFoundException("User not found");

        var member = new ChatMember
        {
            Id = Guid.NewGuid(),
            ChatId = chatId,
            UserId = newUserId,
            Role = ChatMemberRole.Member
        };

        await _chatRoomRepository.AddMemberAsync(member);
        await _chatRoomRepository.SaveChangesAsync();

        // Set after saving, so EF doesn't try to insert the user row again.
        member.User = user;
        return MapMember(member);
    }

    public async Task RemoveMemberAsync(Guid currentUserId, Guid chatId, Guid userId)
    {
        var chat = await GetGroupForDonAsync(currentUserId, chatId);

        if (userId == currentUserId)
            throw new ValidationException("The owner cannot remove themselves");

        var member = chat.Members.FirstOrDefault(m => m.UserId == userId)
            ?? throw new NotFoundException("Member not found");

        await _chatRoomRepository.RemoveMemberAsync(member);
        await _chatRoomRepository.SaveChangesAsync();
    }
}