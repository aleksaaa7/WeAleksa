using System.Security.Claims;
using Chat.Application.DTOs.Push;
using Chat.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PushController : ControllerBase
{
    private readonly PushSubscriptionService _pushSubscriptions;
    private readonly IConfiguration _configuration;

    public PushController(PushSubscriptionService pushSubscriptions, IConfiguration configuration)
    {
        _pushSubscriptions = pushSubscriptions;
        _configuration = configuration;
    }

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("public-key")]
    public IActionResult GetPublicKey()
    {
        return Ok(new { publicKey = _configuration["Push:PublicKey"] });
    }

    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe(SubscribePushRequest request)
    {
        await _pushSubscriptions.SubscribeAsync(UserId, request);
        return NoContent();
    }

    [HttpPost("unsubscribe")]
    public async Task<IActionResult> Unsubscribe(UnsubscribePushRequest request)
    {
        await _pushSubscriptions.UnsubscribeAsync(UserId, request.Endpoint);
        return NoContent();
    }
}