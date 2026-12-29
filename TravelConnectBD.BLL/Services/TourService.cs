using Microsoft.EntityFrameworkCore;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.DAL.Interfaces;

namespace TravelConnectBD.BLL.Services;

public class TourService : ITourService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public TourService(IUnitOfWork unitOfWork, INotificationService notificationService)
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


    public async Task<ServiceResult<List<TourDto>>> SearchToursAsync(
        string? query,
        int? destinationId,
        DateTime? fromDate,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var q = _unitOfWork.Tours.Query()
            .AsNoTracking()
            .Include(t => t.TourGuide).ThenInclude(tg => tg.User)
            .Include(t => t.Destination)
            .Include(t => t.Participants).ThenInclude(p => p.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim().ToLower();
            q = q.Where(t => t.Title.ToLower().Contains(term)
                          || t.Description.ToLower().Contains(term)
                          || t.Destination.Name.ToLower().Contains(term));
        }

        if (destinationId.HasValue)
        {
            q = q.Where(t => t.DestinationId == destinationId.Value);
        }

        if (fromDate.HasValue)
        {
            q = q.Where(t => t.TourDate >= fromDate.Value);
        }

        var tours = await q.OrderBy(t => t.TourDate).ToListAsync(cancellationToken);
        return ServiceResult<List<TourDto>>.Ok(tours.Select(t => MapTour(t, currentUserId)).ToList());
    }

    public async Task<ServiceResult<List<TourDto>>> GetGuideToursAsync(
        int tourGuideUserId,
        CancellationToken cancellationToken = default)
    {
        var guide = await _unitOfWork.TourGuides.FirstOrDefaultAsync(
            tg => tg.UserId == tourGuideUserId,
            cancellationToken);

        if (guide is null)
        {
            return ServiceResult<List<TourDto>>.Fail("Tour Guide profile not found.", 404);
        }

        var tours = await _unitOfWork.Tours.Query()
            .AsNoTracking()
            .Where(t => t.TourGuideId == guide.TourGuideId)
            .Include(t => t.TourGuide).ThenInclude(tg => tg.User)
            .Include(t => t.Destination)
            .Include(t => t.Participants).ThenInclude(p => p.User)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<TourDto>>.Ok(tours.Select(t => MapTour(t, tourGuideUserId)).ToList());
    }

    public async Task<ServiceResult<List<TourDto>>> GetMyParticipationsAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var tours = await _unitOfWork.Tours.Query()
            .AsNoTracking()
            .Include(t => t.TourGuide).ThenInclude(tg => tg.User)
            .Include(t => t.Destination)
            .Include(t => t.Participants).ThenInclude(p => p.User)
            .Where(t => t.Participants.Any(p => p.UserId == userId))
            .OrderBy(t => t.TourDate)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<TourDto>>.Ok(tours.Select(t => MapTour(t, userId)).ToList());
    }

    public async Task<ServiceResult<TourDto>> GetTourByIdAsync(
        int tourId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var tour = await _unitOfWork.Tours.Query()
            .AsNoTracking()
            .Include(t => t.TourGuide).ThenInclude(tg => tg.User)
            .Include(t => t.Destination)
            .Include(t => t.Participants).ThenInclude(p => p.User)
            .FirstOrDefaultAsync(t => t.TourId == tourId, cancellationToken);

        if (tour is null)
        {
            return ServiceResult<TourDto>.Fail("Tour not found.", 404);
        }

        return ServiceResult<TourDto>.Ok(MapTour(tour, currentUserId));
    }

    public async Task<ServiceResult<TourDto>> CreateTourAsync(
        int tourGuideUserId,
        CreateTourDto request,
        CancellationToken cancellationToken = default)
    {
        var guide = await _unitOfWork.TourGuides.FirstOrDefaultAsync(
            tg => tg.UserId == tourGuideUserId,
            cancellationToken);

        if (guide is null)
        {
            return ServiceResult<TourDto>.Fail("Only registered Tour Guides can create tours.", 403);
        }

        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Description))
        {
            return ServiceResult<TourDto>.Fail("Title and description are required.", 400);
        }

        var destinationExists = await _unitOfWork.Destinations.AnyAsync(
            d => d.DestinationId == request.DestinationId,
            cancellationToken);
        if (!destinationExists)
        {
            return ServiceResult<TourDto>.Fail("Selected destination does not exist.", 404);
        }

        var tour = new Tour
        {
            TourGuideId = guide.TourGuideId,
            DestinationId = request.DestinationId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            TourDate = request.TourDate,
            Duration = request.Duration.Trim(),
            CostPerPerson = request.CostPerPerson,
            MaximumParticipants = Math.Max(1, request.MaximumParticipants),
            MeetingPoint = request.MeetingPoint?.Trim(),
            RegistrationDeadline = request.RegistrationDeadline,
            Itinerary = request.Itinerary?.Trim(),
            CoverImage = request.CoverImage,
            Status = TourStatus.Upcoming,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Tours.AddAsync(tour, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetTourByIdAsync(tour.TourId, tourGuideUserId, cancellationToken);
    }

    public async Task<ServiceResult<TourDto>> UpdateTourAsync(
        int tourId,
        int tourGuideUserId,
        CreateTourDto request,
        CancellationToken cancellationToken = default)
    {
        var tour = await _unitOfWork.Tours.Query()
            .Include(t => t.TourGuide)
            .FirstOrDefaultAsync(t => t.TourId == tourId, cancellationToken);

        if (tour is null)
        {
            return ServiceResult<TourDto>.Fail("Tour not found.", 404);
        }

        if (tour.TourGuide.UserId != tourGuideUserId)
        {
            return ServiceResult<TourDto>.Fail("You can only edit your own tours.", 403);
        }

        tour.DestinationId = request.DestinationId;
        tour.Title = request.Title.Trim();
        tour.Description = request.Description.Trim();
        tour.TourDate = request.TourDate;
        tour.Duration = request.Duration.Trim();
        tour.CostPerPerson = request.CostPerPerson;
        tour.MaximumParticipants = Math.Max(1, request.MaximumParticipants);
        tour.MeetingPoint = request.MeetingPoint?.Trim();
        tour.RegistrationDeadline = request.RegistrationDeadline;
        tour.Itinerary = request.Itinerary?.Trim();
        if (!string.IsNullOrWhiteSpace(request.CoverImage))
        {
            tour.CoverImage = request.CoverImage;
        }

        _unitOfWork.Tours.Update(tour);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetTourByIdAsync(tourId, tourGuideUserId, cancellationToken);
    }

    public async Task<ServiceResult<bool>> CancelTourAsync(
        int tourId,
        int tourGuideUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var tour = await _unitOfWork.Tours.Query()
            .Include(t => t.TourGuide)
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.TourId == tourId, cancellationToken);

        if (tour is null)
        {
            return ServiceResult<bool>.Fail("Tour not found.", 404);
        }

        if (tour.TourGuide.UserId != tourGuideUserId && !isAdmin)
        {
            return ServiceResult<bool>.Fail("You can only cancel your own tours.", 403);
        }

        var alreadyCancelled = tour.Status == TourStatus.Cancelled;
        tour.Status = TourStatus.Cancelled;
        _unitOfWork.Tours.Update(tour);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (!alreadyCancelled)
        {
            var affected = tour.Participants
                .Where(p => p.Status is TourParticipantStatus.Approved or TourParticipantStatus.Pending)
                .Select(p => p.UserId)
                .Distinct()
                .ToList();
            foreach (var participantId in affected)
            {
                await NotifyAsync(participantId, "Tour cancelled",
                    $"{tour.Title} on {tour.TourDate:MMM dd} has been cancelled by the organiser.", NotificationType.Tour, tourId, cancellationToken);
            }
        }

        return ServiceResult<bool>.Ok(true, "Tour cancelled.");
    }

    public async Task<ServiceResult<bool>> DeleteTourAsync(
        int tourId,
        int tourGuideUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var tour = await _unitOfWork.Tours.Query()
            .Include(t => t.TourGuide)
            .FirstOrDefaultAsync(t => t.TourId == tourId, cancellationToken);

        if (tour is null)
        {
            return ServiceResult<bool>.Fail("Tour not found.", 404);
        }

        if (tour.TourGuide.UserId != tourGuideUserId && !isAdmin)
        {
            return ServiceResult<bool>.Fail("You can only delete your own tours.", 403);
        }

        _unitOfWork.Tours.Remove(tour);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Ok(true, "Tour deleted.");
    }

    public async Task<ServiceResult<bool>> RequestParticipationAsync(
        int tourId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var tour = await _unitOfWork.Tours.Query()
            .Include(t => t.TourGuide)
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.TourId == tourId, cancellationToken);

        if (tour is null)
        {
            return ServiceResult<bool>.Fail("Tour not found.", 404);
        }

        if (tour.Status == TourStatus.Cancelled || tour.Status == TourStatus.Completed)
        {
            return ServiceResult<bool>.Fail("This tour is no longer accepting participants.", 400);
        }

        var approvedCount = tour.Participants.Count(p => p.Status == TourParticipantStatus.Approved);
        if (approvedCount >= tour.MaximumParticipants)
        {
            return ServiceResult<bool>.Fail("This tour has reached its maximum participant limit.", 400);
        }

        var existing = tour.Participants.FirstOrDefault(p => p.UserId == userId);
        if (existing is not null)
        {
            if (existing.Status == TourParticipantStatus.Pending || existing.Status == TourParticipantStatus.Approved)
            {
                return ServiceResult<bool>.Fail("You have already requested or joined this tour.", 409);
            }

            existing.Status = TourParticipantStatus.Pending;
            existing.RequestedAt = DateTime.UtcNow;
            existing.ApprovedAt = null;
            _unitOfWork.TourParticipants.Update(existing);
        }
        else
        {
            await _unitOfWork.TourParticipants.AddAsync(new TourParticipant
            {
                TourId = tourId,
                UserId = userId,
                Status = TourParticipantStatus.Pending,
                RequestedAt = DateTime.UtcNow
            }, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (tour.TourGuide is not null && tour.TourGuide.UserId != userId)
        {
            var tourist = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
            await NotifyAsync(tour.TourGuide.UserId, "New booking request",
                $"{tourist?.FullName ?? "A traveller"} wants to join {tour.Title}.", NotificationType.Booking, tourId, cancellationToken);
        }

        return ServiceResult<bool>.Ok(true, "Tour participation request submitted.");
    }

    public async Task<ServiceResult<bool>> CancelParticipationAsync(
        int tourId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var participant = await _unitOfWork.TourParticipants.FirstOrDefaultAsync(
            p => p.TourId == tourId && p.UserId == userId,
            cancellationToken);

        if (participant is null)
        {
            return ServiceResult<bool>.Fail("Participation request not found.", 404);
        }

        participant.Status = TourParticipantStatus.Cancelled;
        _unitOfWork.TourParticipants.Update(participant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Ok(true, "Participation cancelled.");
    }

    public async Task<ServiceResult<bool>> HandleParticipationRequestAsync(
        int tourId,
        int participantUserId,
        int tourGuideUserId,
        bool approve,
        CancellationToken cancellationToken = default)
    {
        var tour = await _unitOfWork.Tours.Query()
            .Include(t => t.TourGuide)
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.TourId == tourId, cancellationToken);

        if (tour is null)
        {
            return ServiceResult<bool>.Fail("Tour not found.", 404);
        }

        if (tour.TourGuide.UserId != tourGuideUserId)
        {
            return ServiceResult<bool>.Fail("Only the tour's Tour Guide can approve or reject requests.", 403);
        }

        var participant = tour.Participants.FirstOrDefault(p => p.UserId == participantUserId);
        if (participant is null)
        {
            return ServiceResult<bool>.Fail("Participation request not found.", 404);
        }

        if (approve)
        {
            var approvedCount = tour.Participants.Count(p => p.Status == TourParticipantStatus.Approved);
            if (approvedCount >= tour.MaximumParticipants)
            {
                return ServiceResult<bool>.Fail("Tour has reached its maximum participant limit.", 400);
            }

            participant.Status = TourParticipantStatus.Approved;
            participant.ApprovedAt = DateTime.UtcNow;
        }
        else
        {
            participant.Status = TourParticipantStatus.Rejected;
        }

        _unitOfWork.TourParticipants.Update(participant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await NotifyAsync(participantUserId,
            approve ? "Booking confirmed" : "Booking declined",
            approve ? $"You're on the list for {tour.Title} on {tour.TourDate:MMM dd}."
                    : $"Your request to join {tour.Title} was declined by the guide.",
            NotificationType.Booking, tourId, cancellationToken);

        return ServiceResult<bool>.Ok(true, approve ? "Participant approved." : "Participant rejected.");
    }

    private static TourDto MapTour(Tour tour, int? currentUserId) => new()
    {
        TourId = tour.TourId,
        TourGuideId = tour.TourGuideId,
        TourGuideUserId = tour.TourGuide.UserId,
        TourGuideName = tour.TourGuide.User?.FullName ?? "Tour Guide",
        TourGuideVerification = tour.TourGuide.VerificationStatus,
        DestinationId = tour.DestinationId,
        DestinationName = tour.Destination?.Name ?? string.Empty,
        Title = tour.Title,
        Description = tour.Description,
        TourDate = tour.TourDate,
        Duration = tour.Duration,
        CostPerPerson = tour.CostPerPerson,
        MaximumParticipants = tour.MaximumParticipants,
        ConfirmedParticipantsCount = tour.Participants.Count(p => p.Status == TourParticipantStatus.Approved),
        MeetingPoint = tour.MeetingPoint,
        RegistrationDeadline = tour.RegistrationDeadline,
        Itinerary = tour.Itinerary,
        CoverImage = tour.CoverImage,
        Status = tour.Status,
        CreatedAt = tour.CreatedAt,
        CurrentUserStatus = currentUserId.HasValue
            ? tour.Participants.FirstOrDefault(p => p.UserId == currentUserId.Value)?.Status
            : null,
        Participants = currentUserId.HasValue && tour.TourGuide.UserId == currentUserId.Value
            ? tour.Participants.Select(p => new TourParticipantDto
            {
                ParticipantId = p.ParticipantId,
                UserId = p.UserId,
                FullName = p.User?.FullName ?? "Traveler",
                Email = p.User?.Email ?? string.Empty,
                PhoneNumber = p.User?.PhoneNumber,
                Status = p.Status,
                RequestedAt = p.RequestedAt,
                ApprovedAt = p.ApprovedAt
            }).ToList()
            : new()
    };
}
