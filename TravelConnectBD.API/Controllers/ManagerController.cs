using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{nameof(UserRole.Manager)},{nameof(UserRole.Admin)}")]
public class ManagerController : ControllerBase
{
    private readonly IAdminService _adminService;

    public ManagerController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private UserRole CurrentRole => Enum.Parse<UserRole>(User.FindFirstValue(ClaimTypes.Role)!);

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? search,
        [FromQuery] UserRole? role,
        CancellationToken cancellationToken)
    {
        var result = await _adminService.GetUsersAsync(CurrentUserId, CurrentRole, search, role, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] ManageCreateUserDto request, CancellationToken cancellationToken)
    {
        var result = await _adminService.CreateManagedUserAsync(CurrentUserId, CurrentRole, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("users/{userId:int}")]
    public async Task<IActionResult> UpdateUser(int userId, [FromBody] ManageUpdateUserDto request, CancellationToken cancellationToken)
    {
        var result = await _adminService.UpdateManagedUserAsync(userId, CurrentUserId, CurrentRole, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("users/{userId:int}/status")]
    public async Task<IActionResult> SetUserStatus(int userId, [FromQuery] bool isActive, CancellationToken cancellationToken)
    {
        var result = await _adminService.SetUserActiveStatusAsync(userId, CurrentUserId, CurrentRole, isActive, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("users/{userId:int}")]
    public async Task<IActionResult> DeleteUser(int userId, CancellationToken cancellationToken)
    {
        var result = await _adminService.DeleteManagedUserAsync(userId, CurrentUserId, CurrentRole, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
