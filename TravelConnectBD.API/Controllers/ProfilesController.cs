using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.API.Services;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;

namespace TravelConnectBD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfilesController : ControllerBase
{
    private readonly IProfileService _profileService;
    private readonly IFileStorageService _fileStorage;

    public ProfilesController(IProfileService profileService, IFileStorageService fileStorage)
    {
        _profileService = profileService;
        _fileStorage = fileStorage;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("{userId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProfile(int userId, CancellationToken cancellationToken)
    {
        var result = await _profileService.GetProfileAsync(userId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile(
        [FromBody] UpdateProfileDto request,
        CancellationToken cancellationToken)
    {
        var result = await _profileService.UpdateProfileAsync(CurrentUserId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("me/profile-picture")]
    public async Task<IActionResult> UploadProfilePicture(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var saved = await _fileStorage.SaveImageAsync(file, "profiles", cancellationToken);
        if (!saved.Success || saved.RelativePath is null)
        {
            return BadRequest(ServiceResult<string>.Fail(saved.Error ?? "Upload failed."));
        }

        var result = await _profileService.UpdateProfilePictureAsync(CurrentUserId, saved.RelativePath, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("me/cover-picture")]
    public async Task<IActionResult> UploadCoverPicture(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var saved = await _fileStorage.SaveImageAsync(file, "covers", cancellationToken);
        if (!saved.Success || saved.RelativePath is null)
        {
            return BadRequest(ServiceResult<string>.Fail(saved.Error ?? "Upload failed."));
        }

        var result = await _profileService.UpdateCoverPictureAsync(CurrentUserId, saved.RelativePath, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("me")]
    public async Task<IActionResult> DeleteMyAccount(CancellationToken cancellationToken)
    {
        var result = await _profileService.DeleteOwnAccountAsync(CurrentUserId, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
