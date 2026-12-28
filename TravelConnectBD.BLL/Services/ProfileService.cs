using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.DAL.Interfaces;

namespace TravelConnectBD.BLL.Services;

public class ProfileService : IProfileService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProfileService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ServiceResult<UserSummaryDto>> GetProfileAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.Query()
            .AsNoTracking()
            .Include(u => u.TourGuideProfile)
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

        if (user is null)
        {
            return ServiceResult<UserSummaryDto>.Fail("User not found.", 404);
        }

        return ServiceResult<UserSummaryDto>.Ok(_mapper.Map<UserSummaryDto>(user));
    }

    public async Task<ServiceResult<UserSummaryDto>> UpdateProfileAsync(
        int userId,
        UpdateProfileDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            return ServiceResult<UserSummaryDto>.Fail("Full name is required.", 400);
        }

        var user = await _unitOfWork.Users.Query()
            .Include(u => u.TourGuideProfile)
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

        if (user is null)
        {
            return ServiceResult<UserSummaryDto>.Fail("User not found.", 404);
        }

        user.FullName = request.FullName.Trim();
        user.PhoneNumber = request.PhoneNumber?.Trim();
        user.Bio = request.Bio?.Trim();
        user.CurrentLocation = request.CurrentLocation?.Trim();
        user.UpdatedAt = DateTime.UtcNow;

        if (user.Role == UserRole.TourGuide && user.TourGuideProfile is not null)
        {
            if (request.Experience.HasValue)
            {
                user.TourGuideProfile.Experience = Math.Max(0, request.Experience.Value);
            }
            user.TourGuideProfile.Specialization = request.Specialization?.Trim();
            user.TourGuideProfile.ProfessionalDescription = request.ProfessionalDescription?.Trim();
        }

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<UserSummaryDto>.Ok(_mapper.Map<UserSummaryDto>(user), "Profile updated.");
    }

    public async Task<ServiceResult<string>> UpdateProfilePictureAsync(
        int userId,
        string imagePath,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return ServiceResult<string>.Fail("User not found.", 404);
        }

        user.ProfilePicture = imagePath;
        user.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<string>.Ok(imagePath, "Profile picture updated.");
    }

    public async Task<ServiceResult<string>> UpdateCoverPictureAsync(
        int userId,
        string imagePath,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return ServiceResult<string>.Fail("User not found.", 404);
        }

        user.CoverPicture = imagePath;
        user.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<string>.Ok(imagePath, "Cover picture updated.");
    }

    public async Task<ServiceResult<bool>> DeleteOwnAccountAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return ServiceResult<bool>.Fail("User not found.", 404);
        }

        user.IsDeleted = true;
        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Ok(true, "Account deleted.");
    }
}
