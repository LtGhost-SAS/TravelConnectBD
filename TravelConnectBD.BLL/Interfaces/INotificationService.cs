using TravelConnectBD.BLL.DTOs;

namespace TravelConnectBD.BLL.Interfaces;

public interface INotificationService
{
    Task<ServiceResult<List<NotificationDto>>> GetUserNotificationsAsync(int userId, bool unreadOnly = false, CancellationToken cancellationToken = default);
    Task<ServiceResult<int>> GetUnreadCountAsync(int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<NotificationDto>> CreateNotificationAsync(CreateNotificationDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> MarkAsReadAsync(int notificationId, int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<int>> MarkAllAsReadAsync(int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteNotificationAsync(int notificationId, int userId, CancellationToken cancellationToken = default);
}
