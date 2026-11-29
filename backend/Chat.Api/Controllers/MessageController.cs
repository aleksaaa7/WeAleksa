using System.Security.Claims;
using Chat.Application.DTOs.Message;
using Chat.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessageController : ControllerBase
{
    private readonly MessageService _messageService;

    public MessageController(MessageService messageService)
    {
        _messageService = messageService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("{chatRoomId}")]
    public async Task<ActionResult<IEnumerable<MessageDto>>> GetMessages(
        Guid chatRoomId,
        [FromQuery] Guid? beforeMessageId,
        [FromQuery] int limit = 50)
    {
        var messages = await _messageService.GetMessagesAsync(
            chatRoomId, CurrentUserId, beforeMessageId, limit);
        return Ok(messages);
    }

    [HttpPost("{messageId}")]
    public async Task<ActionResult<MessageDto>> Send(
        Guid messageId,
        SendMessageRequest request)
    {
        var message = await _messageService.SendAsync(messageId, CurrentUserId, request);
        return Ok(message);
    }
}