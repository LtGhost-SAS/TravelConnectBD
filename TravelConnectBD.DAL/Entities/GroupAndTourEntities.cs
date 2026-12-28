using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.DAL.Entities;

public class Group
{
    [Key]
    public int GroupId { get; set; }

    public int CreatorId { get; set; }
    public User Creator { get; set; } = null!;

    [Required, MaxLength(150)]
    public string GroupName { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public int? DestinationId { get; set; }
    public Destination? Destination { get; set; }

    public DateTime? TravelDate { get; set; }

    public int MaximumMembers { get; set; } = 15;

    public GroupPrivacyType PrivacyType { get; set; } = GroupPrivacyType.Public;

    [MaxLength(500)]
    public string? CoverImage { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();
}

public class GroupMember
{
    [Key]
    public int GroupMemberId { get; set; }

    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public GroupMemberStatus Status { get; set; } = GroupMemberStatus.Pending;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}

public class Tour
{
    [Key]
    public int TourId { get; set; }

    public int TourGuideId { get; set; }
    public TourGuide TourGuide { get; set; } = null!;

    public int DestinationId { get; set; }
    public Destination Destination { get; set; } = null!;

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    public DateTime TourDate { get; set; }

    [MaxLength(100)]
    public string Duration { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal CostPerPerson { get; set; }

    public int MaximumParticipants { get; set; }

    [MaxLength(300)]
    public string? MeetingPoint { get; set; }

    public DateTime? RegistrationDeadline { get; set; }

    [MaxLength(4000)]
    public string? Itinerary { get; set; }

    [MaxLength(500)]
    public string? CoverImage { get; set; }

    public TourStatus Status { get; set; } = TourStatus.Upcoming;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TourParticipant> Participants { get; set; } = new List<TourParticipant>();
}

public class TourParticipant
{
    [Key]
    public int ParticipantId { get; set; }

    public int TourId { get; set; }
    public Tour Tour { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public TourParticipantStatus Status { get; set; } = TourParticipantStatus.Pending;

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedAt { get; set; }
}
