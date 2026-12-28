using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Account;

[AllowAnonymous]
public class ProfileModel : PageModel
{
    private readonly ApiClient _api;

    public ProfileModel(ApiClient api) => _api = api;

    public UserSummaryDto? Profile { get; set; }
    public List<PostDto> Posts { get; set; } = new();
    public bool IsOwnProfile { get; set; }
    public string ApiBaseUrl => _api.ApiBaseUrl;

    [BindProperty]
    public UpdateProfileDto UpdateInput { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        int? currentId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var parsed) ? parsed : null;
        if (id is null && currentId is null)
        {
            return RedirectToPage("/Account/Login");
        }

        var targetId = id ?? currentId!.Value;
        IsOwnProfile = currentId.HasValue && targetId == currentId.Value;

        var res = await _api.GetAsync<UserSummaryDto>($"api/profiles/{targetId}");
        if (!res.Success || res.Data is null)
        {
            TempData["StatusMessage"] = res.Message;
            return RedirectToPage("/Index");
        }

        Profile = res.Data;
        UpdateInput = new UpdateProfileDto
        {
            FullName = Profile.FullName,
            PhoneNumber = Profile.PhoneNumber,
            Bio = Profile.Bio,
            CurrentLocation = Profile.CurrentLocation,
            Experience = Profile.TourGuideProfile?.Experience,
            Specialization = Profile.TourGuideProfile?.Specialization,
            ProfessionalDescription = Profile.TourGuideProfile?.ProfessionalDescription
        };

        var posts = await _api.GetAsync<List<PostDto>>($"api/posts/user/{targetId}");
        if (posts.Success && posts.Data is not null)
        {
            Posts = posts.Data;
        }

        return Page();
    }

    [Authorize]
    public async Task<IActionResult> OnPostUpdateAsync()
    {
        var res = await _api.PutAsync<UserSummaryDto>("api/profiles/me", UpdateInput);
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    [Authorize]
    public async Task<IActionResult> OnPostUploadPictureAsync(IFormFile file, string kind)
    {
        if (file is null || file.Length == 0)
        {
            TempData["StatusMessage"] = "Please select an image file.";
            return RedirectToPage();
        }

        using var content = new MultipartFormDataContent();
        await using var stream = file.OpenReadStream();
        content.Add(new StreamContent(stream), "file", file.FileName);

        var endpoint = kind == "cover" ? "api/profiles/me/cover-picture" : "api/profiles/me/profile-picture";
        var res = await _api.PostMultipartAsync<string>(endpoint, content);
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    [Authorize]
    public async Task<IActionResult> OnPostDeleteAccountAsync()
    {
        var res = await _api.DeleteAsync<bool>("api/profiles/me");
        if (res.Success)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Index");
        }

        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }
}
