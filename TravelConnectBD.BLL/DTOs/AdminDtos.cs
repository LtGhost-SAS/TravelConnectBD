using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.BLL.DTOs;

public class ManageCreateUserDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public UserRole Role { get; set; } = UserRole.Tourist;
    public int? Experience { get; set; }
    public string? Specialization { get; set; }
    public string? ProfessionalDescription { get; set; }
}

public class ManageUpdateUserDto
{
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Bio { get; set; }
    public string? CurrentLocation { get; set; }
    public bool IsActive { get; set; } = true;
    public int? Experience { get; set; }
    public string? Specialization { get; set; }
    public VerificationStatus? VerificationStatus { get; set; }
}

public class PlatformStatsDto
{
    public int TotalUsers { get; set; }
    public int TotalTourists { get; set; }
    public int TotalTourGuides { get; set; }
    public int TotalManagers { get; set; }
    public int TotalPosts { get; set; }
    public int TotalGroups { get; set; }
    public int TotalTours { get; set; }
    public int TotalDestinations { get; set; }
    public int PendingReports { get; set; }
}

public class ReportDto
{
    public int ReportId { get; set; }
    public int ReporterId { get; set; }
    public string ReporterName { get; set; } = string.Empty;
    public ReportTargetType TargetType { get; set; }
    public int TargetId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public ReportStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AuditLogDto
{
    public int LogId { get; set; }
    public int PerformedByUserId { get; set; }
    public string PerformedByName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public int? TargetUserId { get; set; }
    public string? TargetUserName { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
