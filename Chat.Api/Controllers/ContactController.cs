using System.Security.Claims;
using Chat.Application.DTOs.Contact;
using Chat.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContactController : ControllerBase
{
    private readonly ContactService _contactService;

    public ContactController(ContactService contactService)
    {
        _contactService = contactService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContactDto>>> GetContacts()
    {
        var contacts = await _contactService.GetContactsAsync(CurrentUserId);
        return Ok(contacts);
    }

    [HttpGet("requests")]
    public async Task<ActionResult<IEnumerable<ContactDto>>> GetIncomingRequests()
    {
        var requests = await _contactService.GetIncomingRequestsAsync(CurrentUserId);
        return Ok(requests);
    }

    [HttpPost]
    public async Task<ActionResult<ContactDto>> SendRequest(AddContactRequest request)
    {
        var contact = await _contactService.SendRequestAsync(CurrentUserId, request);
        return Ok(contact);
    }

    [HttpPost("{contactId}/accept")]
    public async Task<ActionResult<ContactDto>> Accept(Guid contactId)
    {
        var contact = await _contactService.AcceptRequestAsync(CurrentUserId, contactId);
        return Ok(contact);
    }

    [HttpDelete("{contactId}")]
    public async Task<IActionResult> Remove(Guid contactId)
    {
        await _contactService.RemoveContactAsync(CurrentUserId, contactId);
        return NoContent();
    }
}