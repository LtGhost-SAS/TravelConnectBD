using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.BLL.DTOs;

public class RegisterRequestDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public UserRole AccountType { get; set; } = UserRole.Tourist;

    // Optional TourGuide fields during registration
    public int? Experience { get; set; }
    public string? Specialization { get; set; }
    public string? ProfessionalDescription { get; set; }
}

public class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserSummaryDto User { get; set; } = null!;
}

public class UserSummaryDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfilePicture { get; set; }
    public string? CoverPicture { get; set; }
    public string? Bio { get; set; }
    public string? CurrentLocation { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public TourGuideProfileDto? TourGuideProfile { get; set; }
}

public class TourGuideProfileDto
{
    public int TourGuideId { get; set; }
    public int Experience { get; set; }
    public string? Specialization { get; set; }
    public VerificationStatus VerificationStatus { get; set; }
    public string? ProfessionalDescription { get; set; }
}
