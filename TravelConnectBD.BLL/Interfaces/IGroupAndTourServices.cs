using TravelConnectBD.BLL.DTOs;

namespace TravelConnectBD.BLL.Interfaces;

public interface IGroupService
{
    Task<ServiceResult<List<GroupDto>>> SearchGroupsAsync(string? query, int? destinationId, int? currentUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<List<GroupDto>>> GetMyGroupsAsync(int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<GroupDto>> GetGroupByIdAsync(int groupId, int? currentUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<GroupDto>> CreateGroupAsync(int creatorId, CreateGroupDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<GroupDto>> UpdateGroupAsync(int groupId, int userId, CreateGroupDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteGroupAsync(int groupId, int userId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> RequestJoinAsync(int groupId, int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> HandleJoinRequestAsync(int groupId, int memberUserId, int actingUserId, bool approve, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> RemoveMemberAsync(int groupId, int memberUserId, int actingUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> LeaveGroupAsync(int groupId, int userId, CancellationToken cancellationToken = default);
}

public interface ITourService
{
    Task<ServiceResult<List<TourDto>>> SearchToursAsync(string? query, int? destinationId, DateTime? fromDate, int? currentUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<List<TourDto>>> GetGuideToursAsync(int tourGuideUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<List<TourDto>>> GetMyParticipationsAsync(int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<TourDto>> GetTourByIdAsync(int tourId, int? currentUserId, CancellationToken cancellationToken = default);
    Task<ServiceResult<TourDto>> CreateTourAsync(int tourGuideUserId, CreateTourDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<TourDto>> UpdateTourAsync(int tourId, int tourGuideUserId, CreateTourDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> CancelTourAsync(int tourId, int tourGuideUserId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteTourAsync(int tourId, int tourGuideUserId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> RequestParticipationAsync(int tourId, int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> CancelParticipationAsync(int tourId, int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> HandleParticipationRequestAsync(int tourId, int participantUserId, int tourGuideUserId, bool approve, CancellationToken cancellationToken = default);
}
