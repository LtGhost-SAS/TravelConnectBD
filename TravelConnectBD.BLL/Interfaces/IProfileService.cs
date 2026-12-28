using TravelConnectBD.BLL.DTOs;

namespace TravelConnectBD.BLL.Interfaces;

public interface IProfileService
{
    Task<ServiceResult<UserSummaryDto>> GetProfileAsync(int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<UserSummaryDto>> UpdateProfileAsync(int userId, UpdateProfileDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<string>> UpdateProfilePictureAsync(int userId, string imagePath, CancellationToken cancellationToken = default);
    Task<ServiceResult<string>> UpdateCoverPictureAsync(int userId, string imagePath, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteOwnAccountAsync(int userId, CancellationToken cancellationToken = default);
}
