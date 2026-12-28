using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.BLL.DTOs;

public class GroupDto
{
    public int GroupId { get; set; }
    public int CreatorId { get; set; }
    public string CreatorName { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? DestinationId { get; set; }
    public string? DestinationName { get; set; }
    public DateTime? TravelDate { get; set; }
    public int MaximumMembers { get; set; }
    public int CurrentMembersCount { get; set; }
    public GroupPrivacyType PrivacyType { get; set; }
    public string? CoverImage { get; set; }
    public DateTime CreatedAt { get; set; }
    public GroupMemberStatus? CurrentUserStatus { get; set; }
    public List<GroupMemberDto> Members { get; set; } = new();
}

public class GroupMemberDto
{
    public int GroupMemberId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
    public GroupMemberStatus Status { get; set; }
    public DateTime JoinedAt { get; set; }
}

public class CreateGroupDto
{
    public string GroupName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? DestinationId { get; set; }
    public DateTime? TravelDate { get; set; }
    public int MaximumMembers { get; set; } = 15;
    public GroupPrivacyType PrivacyType { get; set; } = GroupPrivacyType.Public;
    public string? CoverImage { get; set; }
}

public class TourDto
{
    public int TourId { get; set; }
    public int TourGuideId { get; set; }
    public int TourGuideUserId { get; set; }
    public string TourGuideName { get; set; } = string.Empty;
    public VerificationStatus TourGuideVerification { get; set; }
    public int DestinationId { get; set; }
    public string DestinationName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime TourDate { get; set; }
    public string Duration { get; set; } = string.Empty;
    public decimal CostPerPerson { get; set; }
    public int MaximumParticipants { get; set; }
    public int ConfirmedParticipantsCount { get; set; }
    public int AvailableSeats => Math.Max(0, MaximumParticipants - ConfirmedParticipantsCount);
    public string? MeetingPoint { get; set; }
    public DateTime? RegistrationDeadline { get; set; }
    public string? Itinerary { get; set; }
    public string? CoverImage { get; set; }
    public TourStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public TourParticipantStatus? CurrentUserStatus { get; set; }
    public List<TourParticipantDto> Participants { get; set; } = new();
}

public class TourParticipantDto
{
    public int ParticipantId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public TourParticipantStatus Status { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
}

public class CreateTourDto
{
    public int DestinationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime TourDate { get; set; }
    public string Duration { get; set; } = string.Empty;
    public decimal CostPerPerson { get; set; }
    public int MaximumParticipants { get; set; } = 15;
    public string? MeetingPoint { get; set; }
    public DateTime? RegistrationDeadline { get; set; }
    public string? Itinerary { get; set; }
    public string? CoverImage { get; set; }
}
