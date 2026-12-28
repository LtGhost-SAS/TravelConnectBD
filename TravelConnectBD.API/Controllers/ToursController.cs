using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ToursController : ControllerBase
{
    private readonly ITourService _tourService;

    public ToursController(ITourService tourService)
    {
        _tourService = tourService;
    }

    private int? TryGetCurrentUserId()
        => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsAdmin => User.IsInRole(UserRole.Admin.ToString());

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Search(
        [FromQuery] string? query,
        [FromQuery] int? destinationId,
        [FromQuery] DateTime? fromDate,
        CancellationToken cancellationToken)
    {
        var result = await _tourService.SearchToursAsync(query, destinationId, fromDate, TryGetCurrentUserId(), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("guide/my")]
    [Authorize(Roles = nameof(UserRole.TourGuide))]
    public async Task<IActionResult> GetMyGuidedTours(CancellationToken cancellationToken)
    {
        var result = await _tourService.GetGuideToursAsync(CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("my-participations")]
    public async Task<IActionResult> GetMyParticipations(CancellationToken cancellationToken)
    {
        var result = await _tourService.GetMyParticipationsAsync(CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{tourId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int tourId, CancellationToken cancellationToken)
    {
        var result = await _tourService.GetTourByIdAsync(tourId, TryGetCurrentUserId(), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.TourGuide))]
    public async Task<IActionResult> Create([FromBody] CreateTourDto request, CancellationToken cancellationToken)
    {
        var result = await _tourService.CreateTourAsync(CurrentUserId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{tourId:int}")]
    [Authorize(Roles = nameof(UserRole.TourGuide))]
    public async Task<IActionResult> Update(int tourId, [FromBody] CreateTourDto request, CancellationToken cancellationToken)
    {
        var result = await _tourService.UpdateTourAsync(tourId, CurrentUserId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{tourId:int}/cancel")]
    [Authorize(Roles = $"{nameof(UserRole.TourGuide)},{nameof(UserRole.Admin)}")]
    public async Task<IActionResult> Cancel(int tourId, CancellationToken cancellationToken)
    {
        var result = await _tourService.CancelTourAsync(tourId, CurrentUserId, IsAdmin, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{tourId:int}")]
    [Authorize(Roles = $"{nameof(UserRole.TourGuide)},{nameof(UserRole.Admin)}")]
    public async Task<IActionResult> Delete(int tourId, CancellationToken cancellationToken)
    {
        var result = await _tourService.DeleteTourAsync(tourId, CurrentUserId, IsAdmin, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{tourId:int}/participate")]
    [Authorize(Roles = nameof(UserRole.Tourist))]
    public async Task<IActionResult> RequestParticipation(int tourId, CancellationToken cancellationToken)
    {
        var result = await _tourService.RequestParticipationAsync(tourId, CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{tourId:int}/cancel-participation")]
    [Authorize(Roles = nameof(UserRole.Tourist))]
    public async Task<IActionResult> CancelParticipation(int tourId, CancellationToken cancellationToken)
    {
        var result = await _tourService.CancelParticipationAsync(tourId, CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{tourId:int}/participants/{participantUserId:int}/handle")]
    [Authorize(Roles = nameof(UserRole.TourGuide))]
    public async Task<IActionResult> HandleParticipation(
        int tourId,
        int participantUserId,
        [FromQuery] bool approve,
        CancellationToken cancellationToken)
    {
        var result = await _tourService.HandleParticipationRequestAsync(tourId, participantUserId, CurrentUserId, approve, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
