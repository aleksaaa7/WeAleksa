using System.Security.Claims;
using Chat.Application.DTOs.Message;
using Chat.Application.Exceptions;
using Chat.Application.Interfaces.Repositories;
using Chat.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Chat.Api.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly MessageService _messageService;
    private readonly IChatRoomRepository _chatRoomRepository;

    public ChatHub(
        MessageService messageService,
        IChatRoomRepository chatRoomRepository)
    {
        _messageService = messageService;
        _chatRoomRepository = chatRoomRepository;
    }

    private Guid CurrentUserId =>
        Guid.Parse(Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task JoinChat(Guid chatRoomId)
    {
        if (!await _chatRoomRepository.IsMemberAsync(chatRoomId, CurrentUserId))
            throw new HubException("You are not a member of this chat");

        await Groups.AddToGroupAsync(Context.ConnectionId, chatRoomId.ToString());
    }

    public async Task LeaveChat(Guid chatRoomId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatRoomId.ToString());
    }

    public async Task SendMessage(Guid messageId, SendMessageRequest request)
    {
        try
        {
            var message = await _messageService.SendAsync(messageId, CurrentUserId, request);

            await Clients.Group(request.ChatRoomId.ToString())
                .SendAsync("ReceiveMessage", message);
        }
        catch (UnauthorizedException ex)
        {
            throw new HubException(ex.Message);
        }
        catch (ForbiddenException ex)
        {
            throw new HubException(ex.Message);
        }
        catch (ValidationException ex)
        {
            throw new HubException(ex.Message);
        }
        catch (NotFoundException ex)
        {
            throw new HubException(ex.Message);
        }
    }
}