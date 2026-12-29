using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.DAL.Interfaces;

namespace TravelConnectBD.BLL.Services;

public class AdminService : IAdminService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IAuditLogService _auditLogService;
    private readonly INotificationService _notificationService;

    public AdminService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IPasswordHasher<User> passwordHasher,
        IAuditLogService auditLogService,
        INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
        _auditLogService = auditLogService;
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


    public async Task<ServiceResult<List<UserSummaryDto>>> GetUsersAsync(
        int actingUserId,
        UserRole actingRole,
        string? search,
        UserRole? filterRole,
        CancellationToken cancellationToken = default)
    {
        var q = _unitOfWork.Users.Query()
            .AsNoTracking()
            .Include(u => u.TourGuideProfile)
            .AsQueryable();

        // Managers can only view Tourists and TourGuides
        if (actingRole == UserRole.Manager)
        {
            q = q.Where(u => u.Role == UserRole.Tourist || u.Role == UserRole.TourGuide);
        }

        if (filterRole.HasValue)
        {
            if (actingRole == UserRole.Manager && filterRole.Value is UserRole.Manager or UserRole.Admin)
            {
                return ServiceResult<List<UserSummaryDto>>.Fail("Managers cannot view Manager or Admin accounts.", 403);
            }
            q = q.Where(u => u.Role == filterRole.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            q = q.Where(u => u.FullName.ToLower().Contains(term) || u.Email.ToLower().Contains(term));
        }

        var users = await q.OrderByDescending(u => u.CreatedAt).ToListAsync(cancellationToken);
        return ServiceResult<List<UserSummaryDto>>.Ok(_mapper.Map<List<UserSummaryDto>>(users));
    }

    public async Task<ServiceResult<UserSummaryDto>> CreateManagedUserAsync(
        int actingUserId,
        UserRole actingRole,
        ManageCreateUserDto request,
        CancellationToken cancellationToken = default)
    {
        if (actingRole == UserRole.Manager && request.Role is UserRole.Manager or UserRole.Admin)
        {
            return ServiceResult<UserSummaryDto>.Fail("Managers cannot create Manager or Admin accounts.", 403);
        }

        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return ServiceResult<UserSummaryDto>.Fail("Full name, email, and password are required.", 400);
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await _unitOfWork.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken))
        {
            return ServiceResult<UserSummaryDto>.Fail("Email already exists.", 409);
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PhoneNumber = request.PhoneNumber?.Trim(),
            Role = request.Role,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        switch (request.Role)
        {
            case UserRole.Tourist:
                user.TouristProfile = new Tourist();
                break;
            case UserRole.TourGuide:
                user.TourGuideProfile = new TourGuide
                {
                    Experience = request.Experience ?? 0,
                    Specialization = request.Specialization?.Trim(),
                    ProfessionalDescription = request.ProfessionalDescription?.Trim(),
                    VerificationStatus = VerificationStatus.Pending
                };
                break;
            case UserRole.Manager:
                user.ManagerProfile = new Manager();
                break;
        }

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditLogService.LogAsync(
            actingUserId,
            "CreateUser",
            user.UserId,
            $"Created {user.Role} account for {user.Email}",
            cancellationToken);

        return ServiceResult<UserSummaryDto>.Ok(_mapper.Map<UserSummaryDto>(user), "User created.", 201);
    }

    public async Task<ServiceResult<UserSummaryDto>> UpdateManagedUserAsync(
        int targetUserId,
        int actingUserId,
        UserRole actingRole,
        ManageUpdateUserDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.Query()
            .Include(u => u.TourGuideProfile)
            .FirstOrDefaultAsync(u => u.UserId == targetUserId, cancellationToken);

        if (user is null)
        {
            return ServiceResult<UserSummaryDto>.Fail("User not found.", 404);
        }

        if (actingRole == UserRole.Manager && user.Role is UserRole.Manager or UserRole.Admin)
        {
            return ServiceResult<UserSummaryDto>.Fail("Managers cannot modify Manager or Admin accounts.", 403);
        }

        user.FullName = request.FullName.Trim();
        user.PhoneNumber = request.PhoneNumber?.Trim();
        user.Bio = request.Bio?.Trim();
        user.CurrentLocation = request.CurrentLocation?.Trim();
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        var verificationChanged = false;

        if (user.Role == UserRole.TourGuide && user.TourGuideProfile is not null)
        {
            if (request.Experience.HasValue)
            {
                user.TourGuideProfile.Experience = Math.Max(0, request.Experience.Value);
            }
            if (request.Specialization is not null)
            {
                user.TourGuideProfile.Specialization = request.Specialization.Trim();
            }
            if (request.VerificationStatus.HasValue)
            {
                verificationChanged = user.TourGuideProfile.VerificationStatus != request.VerificationStatus.Value;
                user.TourGuideProfile.VerificationStatus = request.VerificationStatus.Value;
            }
        }

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditLogService.LogAsync(
            actingUserId,
            "UpdateUser",
            user.UserId,
            $"Updated {user.Role} account ({user.Email})",
            cancellationToken);

        if (verificationChanged && user.TourGuideProfile is not null)
        {
            var status = user.TourGuideProfile.VerificationStatus;
            if (status == VerificationStatus.Verified)
            {
                await NotifyAsync(user.UserId, "You're a verified guide",
                    "Your tour guide profile has been verified. Travellers will now see the verified badge.", NotificationType.System, user.UserId, cancellationToken);
            }
            else if (status == VerificationStatus.Rejected)
            {
                await NotifyAsync(user.UserId, "Guide verification not approved",
                    "Your tour guide profile was not approved. Update your experience and specialisation, then contact support.", NotificationType.System, user.UserId, cancellationToken);
            }
        }

        return ServiceResult<UserSummaryDto>.Ok(_mapper.Map<UserSummaryDto>(user), "User updated.");
    }

    public async Task<ServiceResult<bool>> SetUserActiveStatusAsync(
        int targetUserId,
        int actingUserId,
        UserRole actingRole,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(targetUserId, cancellationToken);
        if (user is null)
        {
            return ServiceResult<bool>.Fail("User not found.", 404);
        }

        if (actingRole == UserRole.Manager && user.Role is UserRole.Manager or UserRole.Admin)
        {
            return ServiceResult<bool>.Fail("Managers cannot change status of Manager or Admin accounts.", 403);
        }

        user.IsActive = isActive;
        user.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditLogService.LogAsync(
            actingUserId,
            isActive ? "ActivateUser" : "DeactivateUser",
            user.UserId,
            $"{(isActive ? "Activated" : "Deactivated")} {user.Email}",
            cancellationToken);

        return ServiceResult<bool>.Ok(true, isActive ? "User activated." : "User deactivated.");
    }

    public async Task<ServiceResult<bool>> DeleteManagedUserAsync(
        int targetUserId,
        int actingUserId,
        UserRole actingRole,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(targetUserId, cancellationToken);
        if (user is null)
        {
            return ServiceResult<bool>.Fail("User not found.", 404);
        }

        if (actingRole == UserRole.Manager && user.Role is UserRole.Manager or UserRole.Admin)
        {
            return ServiceResult<bool>.Fail("Managers cannot delete Manager or Admin accounts.", 403);
        }

        if (user.UserId == actingUserId)
        {
            return ServiceResult<bool>.Fail("You cannot delete your own account from the management panel.", 400);
        }

        user.IsDeleted = true;
        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditLogService.LogAsync(
            actingUserId,
            "DeleteUser",
            user.UserId,
            $"Soft-deleted {user.Role} account ({user.Email})",
            cancellationToken);

        return ServiceResult<bool>.Ok(true, "User deleted.");
    }

    public async Task<ServiceResult<bool>> ChangeUserRoleAsync(
        int targetUserId,
        int actingUserId,
        UserRole newRole,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(targetUserId, cancellationToken);
        if (user is null)
        {
            return ServiceResult<bool>.Fail("User not found.", 404);
        }

        var oldRole = user.Role;
        user.Role = newRole;
        user.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditLogService.LogAsync(
            actingUserId,
            "ChangeRole",
            user.UserId,
            $"Changed role from {oldRole} to {newRole}",
            cancellationToken);

        return ServiceResult<bool>.Ok(true, "Role updated.");
    }

    public async Task<ServiceResult<PlatformStatsDto>> GetPlatformStatsAsync(CancellationToken cancellationToken = default)
    {
        var stats = new PlatformStatsDto
        {
            TotalUsers = await _unitOfWork.Users.Query().CountAsync(cancellationToken),
            TotalTourists = await _unitOfWork.Users.Query().CountAsync(u => u.Role == UserRole.Tourist, cancellationToken),
            TotalTourGuides = await _unitOfWork.Users.Query().CountAsync(u => u.Role == UserRole.TourGuide, cancellationToken),
            TotalManagers = await _unitOfWork.Users.Query().CountAsync(u => u.Role == UserRole.Manager, cancellationToken),
            TotalPosts = await _unitOfWork.Posts.Query().CountAsync(cancellationToken),
            TotalGroups = await _unitOfWork.Groups.Query().CountAsync(cancellationToken),
            TotalTours = await _unitOfWork.Tours.Query().CountAsync(cancellationToken),
            TotalDestinations = await _unitOfWork.Destinations.Query().CountAsync(cancellationToken),
            PendingReports = await _unitOfWork.Reports.Query().CountAsync(r => r.Status == ReportStatus.Pending, cancellationToken)
        };

        return ServiceResult<PlatformStatsDto>.Ok(stats);
    }

    public async Task<ServiceResult<List<ReportDto>>> GetReportsAsync(CancellationToken cancellationToken = default)
    {
        var reports = await _unitOfWork.Reports.Query()
            .AsNoTracking()
            .Include(r => r.Reporter)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReportDto
            {
                ReportId = r.ReportId,
                ReporterId = r.ReporterId,
                ReporterName = r.Reporter.FullName,
                TargetType = r.TargetType,
                TargetId = r.TargetId,
                Reason = r.Reason,
                Status = r.Status,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return ServiceResult<List<ReportDto>>.Ok(reports);
    }

    public async Task<ServiceResult<bool>> UpdateReportStatusAsync(
        int reportId,
        int actingUserId,
        ReportStatus status,
        CancellationToken cancellationToken = default)
    {
        var report = await _unitOfWork.Reports.GetByIdAsync(reportId, cancellationToken);
        if (report is null)
        {
            return ServiceResult<bool>.Fail("Report not found.", 404);
        }

        report.Status = status;
        _unitOfWork.Reports.Update(report);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditLogService.LogAsync(
            actingUserId,
            "UpdateReport",
            null,
            $"Marked report #{reportId} as {status}",
            cancellationToken);

        return ServiceResult<bool>.Ok(true, "Report status updated.");
    }

    public async Task<ServiceResult<List<AuditLogDto>>> GetAuditLogsAsync(
        int take = 100,
        CancellationToken cancellationToken = default)
    {
        var logs = await _unitOfWork.AuditLogs.Query()
            .AsNoTracking()
            .Include(l => l.PerformedByUser)
            .Include(l => l.TargetUser)
            .OrderByDescending(l => l.CreatedAt)
            .Take(Math.Clamp(take, 1, 500))
            .Select(l => new AuditLogDto
            {
                LogId = l.LogId,
                PerformedByUserId = l.PerformedByUserId,
                PerformedByName = l.PerformedByUser.FullName,
                Action = l.Action,
                TargetUserId = l.TargetUserId,
                TargetUserName = l.TargetUser != null ? l.TargetUser.FullName : null,
                Description = l.Description,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return ServiceResult<List<AuditLogDto>>.Ok(logs);
    }
}
