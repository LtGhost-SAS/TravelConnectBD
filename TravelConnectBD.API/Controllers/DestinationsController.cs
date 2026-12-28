using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DestinationsController : ControllerBase
{
    private readonly IDiscoveryService _discoveryService;

    public DestinationsController(IDiscoveryService discoveryService)
    {
        _discoveryService = discoveryService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Search(
        [FromQuery] string? query,
        [FromQuery] string? division,
        [FromQuery] string? district,
        [FromQuery] string? category,
        CancellationToken cancellationToken)
    {
        var result = await _discoveryService.SearchDestinationsAsync(query, division, district, category, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{destinationId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int destinationId, CancellationToken cancellationToken)
    {
        var result = await _discoveryService.GetDestinationByIdAsync(destinationId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Create([FromBody] CreateDestinationDto request, CancellationToken cancellationToken)
    {
        var result = await _discoveryService.CreateDestinationAsync(request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{destinationId:int}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Update(int destinationId, [FromBody] CreateDestinationDto request, CancellationToken cancellationToken)
    {
        var result = await _discoveryService.UpdateDestinationAsync(destinationId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{destinationId:int}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Delete(int destinationId, CancellationToken cancellationToken)
    {
        var result = await _discoveryService.DeleteDestinationAsync(destinationId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
