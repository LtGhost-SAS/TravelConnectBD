using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken cancellationToken)
    {
        var result = await _adminService.GetPlatformStatsAsync(cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers(
        [FromQuery] string? search,
        [FromQuery] UserRole? role,
        CancellationToken cancellationToken)
    {
        var result = await _adminService.GetUsersAsync(CurrentUserId, UserRole.Admin, search, role, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] ManageCreateUserDto request, CancellationToken cancellationToken)
    {
        var result = await _adminService.CreateManagedUserAsync(CurrentUserId, UserRole.Admin, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("users/{userId:int}/role")]
    public async Task<IActionResult> ChangeRole(int userId, [FromQuery] UserRole newRole, CancellationToken cancellationToken)
    {
        var result = await _adminService.ChangeUserRoleAsync(userId, CurrentUserId, newRole, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("reports")]
    public async Task<IActionResult> GetReports(CancellationToken cancellationToken)
    {
        var result = await _adminService.GetReportsAsync(cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("reports/{reportId:int}/status")]
    public async Task<IActionResult> UpdateReportStatus(int reportId, [FromQuery] ReportStatus status, CancellationToken cancellationToken)
    {
        var result = await _adminService.UpdateReportStatusAsync(reportId, CurrentUserId, status, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs([FromQuery] int take = 100, CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetAuditLogsAsync(take, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
