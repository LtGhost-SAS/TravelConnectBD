using TravelConnectBD.BLL.DTOs;

namespace TravelConnectBD.BLL.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<UserSummaryDto>> GetCurrentUserAsync(int userId, CancellationToken cancellationToken = default);
}

public interface IAuditLogService
{
    Task LogAsync(int performedByUserId, string action, int? targetUserId = null, string? description = null, CancellationToken cancellationToken = default);
}
