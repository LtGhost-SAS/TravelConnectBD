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
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetMyNotifications(
        [FromQuery] bool unreadOnly = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _notificationService.GetUserNotificationsAsync(CurrentUserId, unreadOnly, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount(CancellationToken cancellationToken = default)
    {
        var result = await _notificationService.GetUnreadCountAsync(CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Manager)}")]
    public async Task<IActionResult> SendNotification(
        [FromBody] CreateNotificationDto request,
        CancellationToken cancellationToken = default)
    {
        var result = await _notificationService.CreateNotificationAsync(request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{notificationId:int}/read")]
    public async Task<IActionResult> MarkAsRead(int notificationId, CancellationToken cancellationToken = default)
    {
        var result = await _notificationService.MarkAsReadAsync(notificationId, CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken = default)
    {
        var result = await _notificationService.MarkAllAsReadAsync(CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{notificationId:int}")]
    public async Task<IActionResult> DeleteNotification(int notificationId, CancellationToken cancellationToken = default)
    {
        var result = await _notificationService.DeleteNotificationAsync(notificationId, CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
