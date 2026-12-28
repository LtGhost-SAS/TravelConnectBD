using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.BLL.Interfaces;

public interface IDiscoveryService
{
    Task<ServiceResult<List<DestinationDto>>> SearchDestinationsAsync(string? query, string? division, string? district, string? category, CancellationToken cancellationToken = default);
    Task<ServiceResult<DestinationDto>> GetDestinationByIdAsync(int destinationId, CancellationToken cancellationToken = default);
    Task<ServiceResult<DestinationDto>> CreateDestinationAsync(CreateDestinationDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<DestinationDto>> UpdateDestinationAsync(int destinationId, CreateDestinationDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteDestinationAsync(int destinationId, CancellationToken cancellationToken = default);
}

public interface IAdminService
{
    Task<ServiceResult<List<UserSummaryDto>>> GetUsersAsync(int actingUserId, UserRole actingRole, string? search, UserRole? filterRole, CancellationToken cancellationToken = default);
    Task<ServiceResult<UserSummaryDto>> CreateManagedUserAsync(int actingUserId, UserRole actingRole, ManageCreateUserDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<UserSummaryDto>> UpdateManagedUserAsync(int targetUserId, int actingUserId, UserRole actingRole, ManageUpdateUserDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> SetUserActiveStatusAsync(int targetUserId, int actingUserId, UserRole actingRole, bool isActive, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteManagedUserAsync(int targetUserId, int actingUserId, UserRole actingRole, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> ChangeUserRoleAsync(int targetUserId, int actingUserId, UserRole newRole, CancellationToken cancellationToken = default);
    Task<ServiceResult<PlatformStatsDto>> GetPlatformStatsAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<List<ReportDto>>> GetReportsAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> UpdateReportStatusAsync(int reportId, int actingUserId, ReportStatus status, CancellationToken cancellationToken = default);
    Task<ServiceResult<List<AuditLogDto>>> GetAuditLogsAsync(int take = 100, CancellationToken cancellationToken = default);
}
