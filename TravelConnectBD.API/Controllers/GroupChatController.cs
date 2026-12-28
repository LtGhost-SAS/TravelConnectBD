using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;

namespace TravelConnectBD.API.Controllers;

[ApiController]
[Route("api/groups/{groupId:int}/messages")]
[Authorize]
public class GroupChatController : ControllerBase
{
    private readonly IFriendAndChatService _service;

    public GroupChatController(IFriendAndChatService service)
    {
        _service = service;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetMessages(int groupId, CancellationToken cancellationToken)
    {
        var result = await _service.GetGroupMessagesAsync(CurrentUserId, groupId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(int groupId, [FromBody] SendGroupMessageDto request, CancellationToken cancellationToken)
    {
        var result = await _service.SendGroupMessageAsync(CurrentUserId, groupId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
