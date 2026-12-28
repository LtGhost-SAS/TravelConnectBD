namespace TravelConnectBD.BLL.DTOs;

public class UpdateProfileDto
{
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Bio { get; set; }
    public string? CurrentLocation { get; set; }

    // TourGuide-only editable fields (VerificationStatus is never self-editable)
    public int? Experience { get; set; }
    public string? Specialization { get; set; }
    public string? ProfessionalDescription { get; set; }
}
