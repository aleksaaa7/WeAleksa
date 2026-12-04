using System.Security.Claims;
using Chat.Application.DTOs.Media;
using Chat.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MediaController : ControllerBase
{
    private readonly MediaService _mediaService;

    public MediaController(MediaService mediaService)
    {
        _mediaService = mediaService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public async Task<ActionResult<MediaUploadResponse>> Upload(IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        var result = await _mediaService.UploadAsync(
            CurrentUserId, stream, file.ContentType, file.Length);
        return Ok(result);
    }
}