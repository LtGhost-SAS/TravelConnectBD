using System.ComponentModel.DataAnnotations;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.DAL.Entities;

public class User
{
    [Key]
    public int UserId { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }

    [MaxLength(500)]
    public string? ProfilePicture { get; set; }

    [MaxLength(500)]
    public string? CoverPicture { get; set; }

    [MaxLength(1000)]
    public string? Bio { get; set; }

    [MaxLength(150)]
    public string? CurrentLocation { get; set; }

    [Required]
    public UserRole Role { get; set; } = UserRole.Tourist;

    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Role-specific 1:1 profiles
    public Tourist? TouristProfile { get; set; }
    public TourGuide? TourGuideProfile { get; set; }
    public Manager? ManagerProfile { get; set; }
    public Admin? AdminProfile { get; set; }

    // Social & community navigation properties
    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Group> CreatedGroups { get; set; } = new List<Group>();
    public ICollection<GroupMember> GroupMemberships { get; set; } = new List<GroupMember>();
    public ICollection<TourParticipant> TourParticipations { get; set; } = new List<TourParticipant>();
    public ICollection<Report> ReportsSubmitted { get; set; } = new List<Report>();
    public ICollection<AuditLog> AuditLogsPerformed { get; set; } = new List<AuditLog>();
    public ICollection<AuditLog> AuditLogsTargeted { get; set; } = new List<AuditLog>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<Friendship> FriendRequestsSent { get; set; } = new List<Friendship>();
    public ICollection<Friendship> FriendRequestsReceived { get; set; } = new List<Friendship>();
    public ICollection<ChatMessage> MessagesSent { get; set; } = new List<ChatMessage>();
    public ICollection<ChatMessage> MessagesReceived { get; set; } = new List<ChatMessage>();
}

public class Tourist
{
    [Key]
    public int TouristId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}

public class TourGuide
{
    [Key]
    public int TourGuideId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int Experience { get; set; }

    [MaxLength(250)]
    public string? Specialization { get; set; }

    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;

    [MaxLength(1500)]
    public string? ProfessionalDescription { get; set; }

    public ICollection<Tour> Tours { get; set; } = new List<Tour>();
}

public class Manager
{
    [Key]
    public int ManagerId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}

public class Admin
{
    [Key]
    public int AdminId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public bool IsSuperAdmin { get; set; } = true;

    [MaxLength(150)]
    public string? Department { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
