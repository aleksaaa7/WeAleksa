using System.Security.Claims;
using Chat.Application.DTOs.Chat;
using Chat.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly ChatService _chatService;

    public ChatController(ChatService chatService)
    {
        _chatService = chatService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ChatRoomDto>>> GetMyChats()
    {
        var chats = await _chatService.GetUserChatsAsync(CurrentUserId);
        return Ok(chats);
    }

    [HttpPost("direct/{otherUserId}")]
    public async Task<ActionResult<ChatRoomDto>> CreateDirect(Guid otherUserId)
    {
        var chat = await _chatService.CreateDirectChatAsync(CurrentUserId, otherUserId);
        return Ok(chat);
    }

    [HttpPost("group")]
    public async Task<ActionResult<ChatRoomDto>> CreateGroup(CreateChatRequest request)
    {
        var chat = await _chatService.CreateGroupChatAsync(CurrentUserId, request);
        return Ok(chat);
    }
    [HttpPost("{chatId}/read")]
    public async Task<IActionResult> MarkAsRead(Guid chatId, MarkReadRequest request)
    {
        await _chatService.MarkAsReadAsync(CurrentUserId, chatId, request.MessageId);
        return NoContent();
    }
    [HttpGet("{chatId}/members")]
    public async Task<ActionResult<IEnumerable<ChatMemberDto>>> GetMembers(Guid chatId)
    {
        var members = await _chatService.GetMembersAsync(CurrentUserId, chatId);
        return Ok(members);
    }

    [HttpPost("{chatId}/members")]
    public async Task<ActionResult<ChatMemberDto>> AddMember(Guid chatId, AddMemberRequest request)
    {
        var member = await _chatService.AddMemberAsync(CurrentUserId, chatId, request.UserId);
        return Ok(member);
    }

    [HttpDelete("{chatId}/members/{userId}")]
    public async Task<IActionResult> RemoveMember(Guid chatId, Guid userId)
    {
        await _chatService.RemoveMemberAsync(CurrentUserId, chatId, userId);
        return NoContent();
    }
}