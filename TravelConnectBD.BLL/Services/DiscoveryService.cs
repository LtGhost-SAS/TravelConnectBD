using Microsoft.EntityFrameworkCore;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Interfaces;

namespace TravelConnectBD.BLL.Services;

public class DiscoveryService : IDiscoveryService
{
    private readonly IUnitOfWork _unitOfWork;

    public DiscoveryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<List<DestinationDto>>> SearchDestinationsAsync(
        string? query,
        string? division,
        string? district,
        string? category,
        CancellationToken cancellationToken = default)
    {
        var q = _unitOfWork.Destinations.Query()
            .AsNoTracking()
            .Include(d => d.Images)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim().ToLower();
            q = q.Where(d => d.Name.ToLower().Contains(term)
                          || d.Description.ToLower().Contains(term)
                          || d.District.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(division))
        {
            var div = division.Trim().ToLower();
            q = q.Where(d => d.Division.ToLower() == div);
        }

        if (!string.IsNullOrWhiteSpace(district))
        {
            var dist = district.Trim().ToLower();
            q = q.Where(d => d.District.ToLower() == dist);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = category.Trim().ToLower();
            q = q.Where(d => d.Category != null && d.Category.ToLower().Contains(cat));
        }

        var items = await q.OrderBy(d => d.Name).ToListAsync(cancellationToken);
        return ServiceResult<List<DestinationDto>>.Ok(items.Select(MapDestination).ToList());
    }

    public async Task<ServiceResult<DestinationDto>> GetDestinationByIdAsync(
        int destinationId,
        CancellationToken cancellationToken = default)
    {
        var dest = await _unitOfWork.Destinations.Query()
            .AsNoTracking()
            .Include(d => d.Images)
            .FirstOrDefaultAsync(d => d.DestinationId == destinationId, cancellationToken);

        if (dest is null)
        {
            return ServiceResult<DestinationDto>.Fail("Destination not found.", 404);
        }

        return ServiceResult<DestinationDto>.Ok(MapDestination(dest));
    }

    public async Task<ServiceResult<DestinationDto>> CreateDestinationAsync(
        CreateDestinationDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.District) || string.IsNullOrWhiteSpace(request.Division))
        {
            return ServiceResult<DestinationDto>.Fail("Name, District, and Division are required.", 400);
        }

        var dest = new Destination
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            District = request.District.Trim(),
            Division = request.Division.Trim(),
            Category = request.Category?.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            BestTimeToVisit = request.BestTimeToVisit?.Trim(),
            EstimatedCost = request.EstimatedCost,
            Attractions = request.Attractions?.Trim()
        };

        await _unitOfWork.Destinations.AddAsync(dest, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetDestinationByIdAsync(dest.DestinationId, cancellationToken);
    }

    public async Task<ServiceResult<DestinationDto>> UpdateDestinationAsync(
        int destinationId,
        CreateDestinationDto request,
        CancellationToken cancellationToken = default)
    {
        var dest = await _unitOfWork.Destinations.GetByIdAsync(destinationId, cancellationToken);
        if (dest is null)
        {
            return ServiceResult<DestinationDto>.Fail("Destination not found.", 404);
        }

        dest.Name = request.Name.Trim();
        dest.Description = request.Description.Trim();
        dest.District = request.District.Trim();
        dest.Division = request.Division.Trim();
        dest.Category = request.Category?.Trim();
        dest.Latitude = request.Latitude;
        dest.Longitude = request.Longitude;
        dest.BestTimeToVisit = request.BestTimeToVisit?.Trim();
        dest.EstimatedCost = request.EstimatedCost;
        dest.Attractions = request.Attractions?.Trim();

        _unitOfWork.Destinations.Update(dest);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetDestinationByIdAsync(destinationId, cancellationToken);
    }

    public async Task<ServiceResult<bool>> DeleteDestinationAsync(
        int destinationId,
        CancellationToken cancellationToken = default)
    {
        var dest = await _unitOfWork.Destinations.GetByIdAsync(destinationId, cancellationToken);
        if (dest is null)
        {
            return ServiceResult<bool>.Fail("Destination not found.", 404);
        }

        _unitOfWork.Destinations.Remove(dest);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true, "Destination deleted.");
    }

    private static DestinationDto MapDestination(Destination d) => new()
    {
        DestinationId = d.DestinationId,
        Name = d.Name,
        Description = d.Description,
        District = d.District,
        Division = d.Division,
        Category = d.Category,
        Latitude = d.Latitude,
        Longitude = d.Longitude,
        BestTimeToVisit = d.BestTimeToVisit,
        EstimatedCost = d.EstimatedCost,
        Attractions = d.Attractions,
        ImagePaths = d.Images.Select(i => i.ImagePath).ToList()
    };
}
