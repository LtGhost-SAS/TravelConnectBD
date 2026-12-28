using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;

namespace TravelConnectBD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InboxController : ControllerBase
{
    private readonly IFriendAndChatService _service;

    public InboxController(IFriendAndChatService service)
    {
        _service = service;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("conversations")]
    public async Task<IActionResult> GetConversations(CancellationToken cancellationToken)
    {
        var result = await _service.GetFriendsAndConversationsAsync(CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("messages/{friendUserId:int}")]
    public async Task<IActionResult> GetMessages(int friendUserId, CancellationToken cancellationToken)
    {
        var result = await _service.GetMessagesAsync(CurrentUserId, friendUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("messages")]
    public async Task<IActionResult> SendMessage([FromBody] SendMessageDto request, CancellationToken cancellationToken)
    {
        var result = await _service.SendMessageAsync(CurrentUserId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("messages/{friendUserId:int}/read")]
    public async Task<IActionResult> MarkRead(int friendUserId, CancellationToken cancellationToken)
    {
        var result = await _service.MarkConversationReadAsync(CurrentUserId, friendUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
