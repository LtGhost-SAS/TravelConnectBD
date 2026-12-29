using Microsoft.EntityFrameworkCore;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.DAL.Interfaces;

namespace TravelConnectBD.BLL.Services;

public class GroupService : IGroupService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public GroupService(IUnitOfWork unitOfWork, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    // Notifications are best-effort: a failure here must never undo the action itself.
    private async Task NotifyAsync(int userId, string title, string message, NotificationType type, int? referenceId, CancellationToken cancellationToken)
    {
        try
        {
            await _notificationService.CreateNotificationAsync(new CreateNotificationDto
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                ReferenceId = referenceId
            }, cancellationToken);
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
        }
    }

    public async Task<ServiceResult<List<GroupDto>>> SearchGroupsAsync(
        string? query,
        int? destinationId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var q = _unitOfWork.Groups.Query()
            .AsNoTracking()
            .Include(g => g.Creator)
            .Include(g => g.Destination)
            .Include(g => g.Members).ThenInclude(m => m.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim().ToLower();
            q = q.Where(g => g.GroupName.ToLower().Contains(term)
                          || (g.Description != null && g.Description.ToLower().Contains(term)));
        }

        if (destinationId.HasValue)
        {
            q = q.Where(g => g.DestinationId == destinationId.Value);
        }

        var groups = await q.OrderByDescending(g => g.CreatedAt).ToListAsync(cancellationToken);
        return ServiceResult<List<GroupDto>>.Ok(groups.Select(g => MapGroup(g, currentUserId)).ToList());
    }

    public async Task<ServiceResult<List<GroupDto>>> GetMyGroupsAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var groups = await _unitOfWork.Groups.Query()
            .AsNoTracking()
            .Include(g => g.Creator)
            .Include(g => g.Destination)
            .Include(g => g.Members).ThenInclude(m => m.User)
            .Where(g => g.CreatorId == userId || g.Members.Any(m => m.UserId == userId && m.Status != GroupMemberStatus.Left))
            .OrderByDescending(g => g.CreatedAt)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<GroupDto>>.Ok(groups.Select(g => MapGroup(g, userId)).ToList());
    }

    public async Task<ServiceResult<GroupDto>> GetGroupByIdAsync(
        int groupId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var group = await _unitOfWork.Groups.Query()
            .AsNoTracking()
            .Include(g => g.Creator)
            .Include(g => g.Destination)
            .Include(g => g.Members).ThenInclude(m => m.User)
            .FirstOrDefaultAsync(g => g.GroupId == groupId, cancellationToken);

        if (group is null)
        {
            return ServiceResult<GroupDto>.Fail("Group not found.", 404);
        }

        return ServiceResult<GroupDto>.Ok(MapGroup(group, currentUserId));
    }

    public async Task<ServiceResult<GroupDto>> CreateGroupAsync(
        int creatorId,
        CreateGroupDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.GroupName))
        {
            return ServiceResult<GroupDto>.Fail("Group name is required.", 400);
        }

        if (request.MaximumMembers < 2)
        {
            return ServiceResult<GroupDto>.Fail("Maximum members must be at least 2.", 400);
        }

        var group = new Group
        {
            CreatorId = creatorId,
            GroupName = request.GroupName.Trim(),
            Description = request.Description?.Trim(),
            DestinationId = request.DestinationId,
            TravelDate = request.TravelDate,
            MaximumMembers = request.MaximumMembers,
            PrivacyType = request.PrivacyType,
            CoverImage = request.CoverImage,
            CreatedAt = DateTime.UtcNow,
            Members = new List<GroupMember>
            {
                new()
                {
                    UserId = creatorId,
                    Status = GroupMemberStatus.Approved,
                    JoinedAt = DateTime.UtcNow
                }
            }
        };

        await _unitOfWork.Groups.AddAsync(group, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetGroupByIdAsync(group.GroupId, creatorId, cancellationToken);
    }

    public async Task<ServiceResult<GroupDto>> UpdateGroupAsync(
        int groupId,
        int userId,
        CreateGroupDto request,
        CancellationToken cancellationToken = default)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(groupId, cancellationToken);
        if (group is null)
        {
            return ServiceResult<GroupDto>.Fail("Group not found.", 404);
        }

        if (group.CreatorId != userId)
        {
            return ServiceResult<GroupDto>.Fail("Only the group creator can edit this group.", 403);
        }

        group.GroupName = request.GroupName.Trim();
        group.Description = request.Description?.Trim();
        group.DestinationId = request.DestinationId;
        group.TravelDate = request.TravelDate;
        group.MaximumMembers = Math.Max(2, request.MaximumMembers);
        group.PrivacyType = request.PrivacyType;
        if (!string.IsNullOrWhiteSpace(request.CoverImage))
        {
            group.CoverImage = request.CoverImage;
        }

        _unitOfWork.Groups.Update(group);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetGroupByIdAsync(groupId, userId, cancellationToken);
    }

    public async Task<ServiceResult<bool>> DeleteGroupAsync(
        int groupId,
        int userId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(groupId, cancellationToken);
        if (group is null)
        {
            return ServiceResult<bool>.Fail("Group not found.", 404);
        }

        if (group.CreatorId != userId && !isAdmin)
        {
            return ServiceResult<bool>.Fail("Only the group creator or an Admin can delete this group.", 403);
        }

        _unitOfWork.Groups.Remove(group);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Ok(true, "Group deleted.");
    }

    public async Task<ServiceResult<bool>> RequestJoinAsync(
        int groupId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var group = await _unitOfWork.Groups.Query()
            .Include(g => g.Members)
            .FirstOrDefaultAsync(g => g.GroupId == groupId, cancellationToken);

        if (group is null)
        {
            return ServiceResult<bool>.Fail("Group not found.", 404);
        }

        var approvedCount = group.Members.Count(m => m.Status == GroupMemberStatus.Approved);
        if (approvedCount >= group.MaximumMembers)
        {
            return ServiceResult<bool>.Fail("This travel group has reached its maximum member limit.", 400);
        }

        var existing = group.Members.FirstOrDefault(m => m.UserId == userId);
        if (existing is not null)
        {
            if (existing.Status == GroupMemberStatus.Pending || existing.Status == GroupMemberStatus.Approved)
            {
                return ServiceResult<bool>.Fail("You already have an active or pending membership for this group.", 409);
            }

            existing.Status = GroupMemberStatus.Pending;
            existing.JoinedAt = DateTime.UtcNow;
            _unitOfWork.GroupMembers.Update(existing);
        }
        else
        {
            await _unitOfWork.GroupMembers.AddAsync(new GroupMember
            {
                GroupId = groupId,
                UserId = userId,
                Status = GroupMemberStatus.Pending,
                JoinedAt = DateTime.UtcNow
            }, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (group.CreatorId != userId)
        {
            var requester = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
            await NotifyAsync(group.CreatorId, "New join request",
                $"{requester?.FullName ?? "Someone"} wants to join {group.GroupName}.", NotificationType.Group, groupId, cancellationToken);
        }

        return ServiceResult<bool>.Ok(true, "Join request submitted.");
    }

    public async Task<ServiceResult<bool>> HandleJoinRequestAsync(
        int groupId,
        int memberUserId,
        int actingUserId,
        bool approve,
        CancellationToken cancellationToken = default)
    {
        var group = await _unitOfWork.Groups.Query()
            .Include(g => g.Members)
            .FirstOrDefaultAsync(g => g.GroupId == groupId, cancellationToken);

        if (group is null)
        {
            return ServiceResult<bool>.Fail("Group not found.", 404);
        }

        if (group.CreatorId != actingUserId)
        {
            return ServiceResult<bool>.Fail("Only the group creator can manage join requests.", 403);
        }

        var membership = group.Members.FirstOrDefault(m => m.UserId == memberUserId);
        if (membership is null)
        {
            return ServiceResult<bool>.Fail("Membership request not found.", 404);
        }

        if (approve)
        {
            var approvedCount = group.Members.Count(m => m.Status == GroupMemberStatus.Approved);
            if (approvedCount >= group.MaximumMembers)
            {
                return ServiceResult<bool>.Fail("Group is already at maximum capacity.", 400);
            }
            membership.Status = GroupMemberStatus.Approved;
            membership.JoinedAt = DateTime.UtcNow;
        }
        else
        {
            membership.Status = GroupMemberStatus.Rejected;
        }

        _unitOfWork.GroupMembers.Update(membership);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await NotifyAsync(memberUserId,
            approve ? "Join request approved" : "Join request declined",
            approve ? $"You're now a member of {group.GroupName}. Say hello in the group chat."
                    : $"Your request to join {group.GroupName} was declined.",
            NotificationType.Group, groupId, cancellationToken);

        return ServiceResult<bool>.Ok(true, approve ? "Member approved." : "Request rejected.");
    }

    public async Task<ServiceResult<bool>> RemoveMemberAsync(
        int groupId,
        int memberUserId,
        int actingUserId,
        CancellationToken cancellationToken = default)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(groupId, cancellationToken);
        if (group is null)
        {
            return ServiceResult<bool>.Fail("Group not found.", 404);
        }

        if (group.CreatorId != actingUserId)
        {
            return ServiceResult<bool>.Fail("Only the group creator can remove members.", 403);
        }

        if (memberUserId == group.CreatorId)
        {
            return ServiceResult<bool>.Fail("The group creator cannot be removed.", 400);
        }

        var membership = await _unitOfWork.GroupMembers.FirstOrDefaultAsync(
            m => m.GroupId == groupId && m.UserId == memberUserId,
            cancellationToken);

        if (membership is null)
        {
            return ServiceResult<bool>.Fail("Member not found.", 404);
        }

        membership.Status = GroupMemberStatus.Left;
        _unitOfWork.GroupMembers.Update(membership);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Ok(true, "Member removed.");
    }

    public async Task<ServiceResult<bool>> LeaveGroupAsync(
        int groupId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(groupId, cancellationToken);
        if (group is null)
        {
            return ServiceResult<bool>.Fail("Group not found.", 404);
        }

        if (group.CreatorId == userId)
        {
            return ServiceResult<bool>.Fail("Group creator cannot leave; delete the group instead.", 400);
        }

        var membership = await _unitOfWork.GroupMembers.FirstOrDefaultAsync(
            m => m.GroupId == groupId && m.UserId == userId,
            cancellationToken);

        if (membership is null)
        {
            return ServiceResult<bool>.Fail("Membership not found.", 404);
        }

        membership.Status = GroupMemberStatus.Left;
        _unitOfWork.GroupMembers.Update(membership);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Ok(true, "You left the group.");
    }

    private static GroupDto MapGroup(Group group, int? currentUserId) => new()
    {
        GroupId = group.GroupId,
        CreatorId = group.CreatorId,
        CreatorName = group.Creator?.FullName ?? "Unknown",
        GroupName = group.GroupName,
        Description = group.Description,
        DestinationId = group.DestinationId,
        DestinationName = group.Destination?.Name,
        TravelDate = group.TravelDate,
        MaximumMembers = group.MaximumMembers,
        CurrentMembersCount = group.Members.Count(m => m.Status == GroupMemberStatus.Approved),
        PrivacyType = group.PrivacyType,
        CoverImage = group.CoverImage,
        CreatedAt = group.CreatedAt,
        CurrentUserStatus = currentUserId.HasValue
            ? group.Members.FirstOrDefault(m => m.UserId == currentUserId.Value)?.Status
            : null,
        Members = group.Members
            .Where(m => m.Status == GroupMemberStatus.Approved || (currentUserId.HasValue && group.CreatorId == currentUserId.Value && m.Status == GroupMemberStatus.Pending))
            .Select(m => new GroupMemberDto
            {
                GroupMemberId = m.GroupMemberId,
                UserId = m.UserId,
                FullName = m.User?.FullName ?? "Traveler",
                ProfilePicture = m.User?.ProfilePicture,
                Status = m.Status,
                JoinedAt = m.JoinedAt
            }).ToList()
    };
}
