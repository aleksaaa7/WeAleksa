using Chat.Application.DTOs.Message;
using Chat.Application.Exceptions;
using Chat.Application.Interfaces.Repositories;
using Chat.Application.Interfaces.Services;
using Chat.Domain.Entities;
using Chat.Domain.Enums;

namespace Chat.Application.Services;

public class MessageService
{
    private const string MediaBucket = "media";
    private const int MediaUrlSeconds = 3600;

    private readonly IMessageRepository _messageRepository;
    private readonly IChatRoomRepository _chatRoomRepository;
    private readonly IUserRepository _userRepository;
    private readonly IEncryptionService _encryptionService;
    private readonly IFileStorage _fileStorage;
    private readonly IPushService _pushService;

    public MessageService(
        IMessageRepository messageRepository,
        IChatRoomRepository chatRoomRepository,
        IUserRepository userRepository,
        IEncryptionService encryptionService,
        IFileStorage fileStorage,
        IPushService pushService)
    {
        _messageRepository = messageRepository;
        _chatRoomRepository = chatRoomRepository;
        _userRepository = userRepository;
        _encryptionService = encryptionService;
        _fileStorage = fileStorage;
        _pushService = pushService;
    }

    public async Task<MessageDto> SendAsync(Guid messageId, Guid senderId, SendMessageRequest request)
    {
        if (!await _chatRoomRepository.IsMemberAsync(request.ChatRoomId, senderId))
            throw new UnauthorizedException("You are not a member of this chat");

        var sender = await _userRepository.GetByIdAsync(senderId)
            ?? throw new NotFoundException("User not found");

        if (await _messageRepository.ExistsAsync(messageId))
            throw new ValidationException("Duplicate message");

        string? encryptedContent = null;
        string? iv = null;

        if (request.Type == MessageType.Text)
        {
            if (string.IsNullOrWhiteSpace(request.Content))
                throw new ValidationException("Content cannot be empty for a text message");

            if (request.Content.Length > 4000)
                throw new ValidationException("Message is too long");

            if (request.MediaId != null)
                throw new ValidationException("Text messages cannot have media");

            (encryptedContent, iv) = _encryptionService.Encrypt(request.Content);
        }
        else
        {
            if (request.MediaId == null)
                throw new ValidationException("Media messages require a MediaId");

            if (request.MediaId.Contains("..") ||
                !request.MediaId.StartsWith($"{senderId}/"))
                throw new ForbiddenException("You can only send your own uploads");
        }

        var message = new Message
        {
            Id = messageId,
            ChatRoomId = request.ChatRoomId,
            SenderId = senderId,
            Type = request.Type,
            Content = encryptedContent,
            IV = iv,
            MediaId = request.MediaId,
            DurationMs = request.DurationMs,
            CreatedAt = DateTime.UtcNow
        };

        await _messageRepository.AddAsync(message);
        await _messageRepository.SaveChangesAsync();

        string? mediaUrl = null;
        if (message.MediaId != null)
            mediaUrl = await _fileStorage.GetSignedUrlAsync(
                message.MediaId, MediaBucket, MediaUrlSeconds);

        await NotifyMembersAsync(
            message.ChatRoomId, senderId, sender.DisplayName, message.Type, request.Content);

        return new MessageDto
        {
            Id = message.Id,
            ChatRoomId = message.ChatRoomId,
            SenderId = message.SenderId,
            SenderName = sender.DisplayName,
            Type = message.Type,
            Content = request.Content,
            MediaUrl = mediaUrl,
            DurationMs = message.DurationMs,
            CreatedAt = message.CreatedAt
        };
    }

    public async Task<IEnumerable<MessageDto>> GetMessagesAsync(
        Guid chatRoomId,
        Guid userId,
        Guid? beforeMessageId,
        int pageSize = 50)
    {
        if (!await _chatRoomRepository.IsMemberAsync(chatRoomId, userId))
            throw new UnauthorizedException("You are not a member of this chat");

        pageSize = Math.Clamp(pageSize, 1, 100);

        var messages = await _messageRepository
            .GetChatMessagesAsync(chatRoomId, beforeMessageId, pageSize);

        var result = new List<MessageDto>();

        foreach (var message in messages)
        {
            string? content = null;
            string? mediaUrl = null;

            if (message.Type == MessageType.Text && message.Content != null)
                content = _encryptionService.Decrypt(message.Content, message.IV!);

            if (message.MediaId != null)
                mediaUrl = await _fileStorage.GetSignedUrlAsync(
                    message.MediaId, MediaBucket, MediaUrlSeconds);

            result.Add(new MessageDto
            {
                Id = message.Id,
                ChatRoomId = message.ChatRoomId,
                SenderId = message.SenderId,
                SenderName = message.Sender.DisplayName,
                Type = message.Type,
                Content = content,
                MediaUrl = mediaUrl,
                DurationMs = message.DurationMs,
                CreatedAt = message.CreatedAt
            });
        }

        return result;
    }

    private async Task NotifyMembersAsync(
     Guid chatRoomId, Guid senderId, string senderName, MessageType type, string? content)
    {
        try
        {
            var chat = await _chatRoomRepository.GetByIdAsync(chatRoomId);
            if (chat == null) return;

            Console.WriteLine($"PUSH: chat has {chat.Members.Count} members");

            var title = chat.Type == ChatType.Group
                ? $"{chat.Title}: {senderName}"
                : senderName;

            var body = type switch
            {
                MessageType.Text => content!.Length > 100 ? content[..100] + "..." : content,
                MessageType.Image => "Photo",
                _ => "Voice message"
            };

            var url = $"/chat/{chatRoomId}";

            foreach (var member in chat.Members.Where(m => m.UserId != senderId))
            {
                Console.WriteLine($"PUSH: sending to {member.UserId}");
                await _pushService.SendToUserAsync(member.UserId, title, body, url);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }
}