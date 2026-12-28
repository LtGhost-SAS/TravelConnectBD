using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.BLL.Interfaces;

namespace TravelConnectBD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FriendsController : ControllerBase
{
    private readonly IFriendAndChatService _service;

    public FriendsController(IFriendAndChatService service)
    {
        _service = service;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("tourists")]
    public async Task<IActionResult> SearchTourists([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var result = await _service.SearchTouristsAsync(CurrentUserId, search, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("requests")]
    public async Task<IActionResult> GetPendingRequests(CancellationToken cancellationToken)
    {
        var result = await _service.GetPendingRequestsAsync(CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetFriends(CancellationToken cancellationToken)
    {
        var result = await _service.GetFriendsAndConversationsAsync(CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("requests/{targetUserId:int}")]
    public async Task<IActionResult> SendRequest(int targetUserId, CancellationToken cancellationToken)
    {
        var result = await _service.SendFriendRequestAsync(CurrentUserId, targetUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("requests/{friendshipId:int}/respond")]
    public async Task<IActionResult> Respond(int friendshipId, [FromQuery] bool accept, CancellationToken cancellationToken)
    {
        var result = await _service.RespondToFriendRequestAsync(CurrentUserId, friendshipId, accept, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{friendUserId:int}")]
    public async Task<IActionResult> RemoveFriend(int friendUserId, CancellationToken cancellationToken)
    {
        var result = await _service.RemoveFriendAsync(CurrentUserId, friendUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
