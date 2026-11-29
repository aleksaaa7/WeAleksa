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
}