using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.DAL.Entities;

public class Destination
{
    [Key]
    public int DestinationId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string District { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Division { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Category { get; set; }

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [MaxLength(200)]
    public string? BestTimeToVisit { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? EstimatedCost { get; set; }

    [MaxLength(2000)]
    public string? Attractions { get; set; }

    public ICollection<DestinationImage> Images { get; set; } = new List<DestinationImage>();
    public ICollection<Group> Groups { get; set; } = new List<Group>();
    public ICollection<Tour> Tours { get; set; } = new List<Tour>();
}

public class DestinationImage
{
    [Key]
    public int ImageId { get; set; }

    public int DestinationId { get; set; }
    public Destination Destination { get; set; } = null!;

    [Required, MaxLength(500)]
    public string ImagePath { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}

public class Report
{
    [Key]
    public int ReportId { get; set; }

    public int ReporterId { get; set; }
    public User Reporter { get; set; } = null!;

    public ReportTargetType TargetType { get; set; }
    public int TargetId { get; set; }

    [Required, MaxLength(1000)]
    public string Reason { get; set; } = string.Empty;

    public ReportStatus Status { get; set; } = ReportStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AuditLog
{
    [Key]
    public int LogId { get; set; }

    public int PerformedByUserId { get; set; }
    public User PerformedByUser { get; set; } = null!;

    [Required, MaxLength(150)]
    public string Action { get; set; } = string.Empty;

    public int? TargetUserId { get; set; }
    public User? TargetUser { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
