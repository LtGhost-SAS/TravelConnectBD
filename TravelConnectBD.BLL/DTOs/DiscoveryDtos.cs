namespace TravelConnectBD.BLL.DTOs;

public class DestinationDto
{
    public int DestinationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string Division { get; set; } = string.Empty;
    public string? Category { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? BestTimeToVisit { get; set; }
    public decimal? EstimatedCost { get; set; }
    public string? Attractions { get; set; }
    public List<string> ImagePaths { get; set; } = new();
}

public class CreateDestinationDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string Division { get; set; } = string.Empty;
    public string? Category { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? BestTimeToVisit { get; set; }
    public decimal? EstimatedCost { get; set; }
    public string? Attractions { get; set; }
}
