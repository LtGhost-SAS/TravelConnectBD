using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GroupsController : ControllerBase
{
    private readonly IGroupService _groupService;

    public GroupsController(IGroupService groupService)
    {
        _groupService = groupService;
    }

    private int? TryGetCurrentUserId()
        => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsAdmin => User.IsInRole(UserRole.Admin.ToString());

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Search(
        [FromQuery] string? query,
        [FromQuery] int? destinationId,
        CancellationToken cancellationToken)
    {
        var result = await _groupService.SearchGroupsAsync(query, destinationId, TryGetCurrentUserId(), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyGroups(CancellationToken cancellationToken)
    {
        var result = await _groupService.GetMyGroupsAsync(CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{groupId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int groupId, CancellationToken cancellationToken)
    {
        var result = await _groupService.GetGroupByIdAsync(groupId, TryGetCurrentUserId(), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGroupDto request, CancellationToken cancellationToken)
    {
        var result = await _groupService.CreateGroupAsync(CurrentUserId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{groupId:int}")]
    public async Task<IActionResult> Update(int groupId, [FromBody] CreateGroupDto request, CancellationToken cancellationToken)
    {
        var result = await _groupService.UpdateGroupAsync(groupId, CurrentUserId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{groupId:int}")]
    public async Task<IActionResult> Delete(int groupId, CancellationToken cancellationToken)
    {
        var result = await _groupService.DeleteGroupAsync(groupId, CurrentUserId, IsAdmin, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{groupId:int}/join")]
    public async Task<IActionResult> RequestJoin(int groupId, CancellationToken cancellationToken)
    {
        var result = await _groupService.RequestJoinAsync(groupId, CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{groupId:int}/members/{memberUserId:int}/handle")]
    public async Task<IActionResult> HandleRequest(
        int groupId,
        int memberUserId,
        [FromQuery] bool approve,
        CancellationToken cancellationToken)
    {
        var result = await _groupService.HandleJoinRequestAsync(groupId, memberUserId, CurrentUserId, approve, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{groupId:int}/members/{memberUserId:int}")]
    public async Task<IActionResult> RemoveMember(int groupId, int memberUserId, CancellationToken cancellationToken)
    {
        var result = await _groupService.RemoveMemberAsync(groupId, memberUserId, CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{groupId:int}/leave")]
    public async Task<IActionResult> Leave(int groupId, CancellationToken cancellationToken)
    {
        var result = await _groupService.LeaveGroupAsync(groupId, CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
