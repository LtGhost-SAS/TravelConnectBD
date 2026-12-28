using Microsoft.EntityFrameworkCore;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Interfaces;

namespace TravelConnectBD.BLL.Services;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<List<NotificationDto>>> GetUserNotificationsAsync(
        int userId,
        bool unreadOnly = false,
        CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Notifications.Query()
            .Where(n => n.UserId == userId);

        if (unreadOnly)
            query = query.Where(n => !n.IsRead);

        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationDto
            {
                NotificationId = n.NotificationId,
                UserId = n.UserId,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                IsRead = n.IsRead,
                ReferenceId = n.ReferenceId,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return ServiceResult<List<NotificationDto>>.Ok(items);
    }

    public async Task<ServiceResult<int>> GetUnreadCountAsync(int userId, CancellationToken cancellationToken = default)
    {
        var count = await _unitOfWork.Notifications.Query()
            .CountAsync(n => n.UserId == userId && !n.IsRead, cancellationToken);

        return ServiceResult<int>.Ok(count);
    }

    public async Task<ServiceResult<NotificationDto>> CreateNotificationAsync(
        CreateNotificationDto request,
        CancellationToken cancellationToken = default)
    {
        var userExists = await _unitOfWork.Users.Query()
            .AnyAsync(u => u.UserId == request.UserId, cancellationToken);

        if (!userExists)
            return ServiceResult<NotificationDto>.Fail("Target user not found.", 404);

        var notification = new Notification
        {
            UserId = request.UserId,
            Title = request.Title.Trim(),
            Message = request.Message.Trim(),
            Type = request.Type,
            ReferenceId = request.ReferenceId,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Notifications.AddAsync(notification, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = new NotificationDto
        {
            NotificationId = notification.NotificationId,
            UserId = notification.UserId,
            Title = notification.Title,
            Message = notification.Message,
            Type = notification.Type,
            IsRead = notification.IsRead,
            ReferenceId = notification.ReferenceId,
            CreatedAt = notification.CreatedAt
        };

        return ServiceResult<NotificationDto>.Ok(dto, "Notification sent.", 201);
    }

    public async Task<ServiceResult<bool>> MarkAsReadAsync(
        int notificationId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var notification = await _unitOfWork.Notifications.Query()
            .FirstOrDefaultAsync(n => n.NotificationId == notificationId && n.UserId == userId, cancellationToken);

        if (notification is null)
            return ServiceResult<bool>.Fail("Notification not found.", 404);

        notification.IsRead = true;
        _unitOfWork.Notifications.Update(notification);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Ok(true, "Notification marked as read.");
    }

    public async Task<ServiceResult<int>> MarkAllAsReadAsync(int userId, CancellationToken cancellationToken = default)
    {
        var unread = await _unitOfWork.Notifications.Query()
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync(cancellationToken);

        foreach (var notification in unread)
        {
            notification.IsRead = true;
            _unitOfWork.Notifications.Update(notification);
        }

        if (unread.Count > 0)
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<int>.Ok(unread.Count, $"{unread.Count} notification(s) marked as read.");
    }

    public async Task<ServiceResult<bool>> DeleteNotificationAsync(
        int notificationId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var notification = await _unitOfWork.Notifications.Query()
            .FirstOrDefaultAsync(n => n.NotificationId == notificationId && n.UserId == userId, cancellationToken);

        if (notification is null)
            return ServiceResult<bool>.Fail("Notification not found.", 404);

        _unitOfWork.Notifications.Remove(notification);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Ok(true, "Notification deleted.");
    }
}
