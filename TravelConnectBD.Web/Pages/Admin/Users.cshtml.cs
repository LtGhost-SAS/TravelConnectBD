using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Admin;

[Authorize(Roles = "Admin")]
public class UsersModel : PageModel
{
    private readonly ApiClient _api;

    public UsersModel(ApiClient api) => _api = api;

    public List<UserSummaryDto> Users { get; set; } = new();
    public string? Search { get; set; }
    public bool PendingOnly { get; set; }
    public int PendingGuides { get; set; }

    public async Task OnGetAsync(string? search, bool pending = false)
    {
        Search = search;
        PendingOnly = pending;
        var res = await _api.GetAsync<List<UserSummaryDto>>($"api/admin/users?search={Uri.EscapeDataString(search ?? "")}");
        if (res.Success && res.Data is not null) Users = res.Data;
        PendingGuides = Users.Count(IsPendingGuide);
        if (pending) Users = Users.Where(IsPendingGuide).ToList();
    }

    public static bool IsPendingGuide(UserSummaryDto u)
        => u.Role == UserRole.TourGuide && u.TourGuideProfile?.VerificationStatus == VerificationStatus.Pending;

    // Approve or reject a tour guide. The update endpoint replaces the whole profile,
    // so the user's current details are sent back unchanged with the new status.
    public async Task<IActionResult> OnPostVerifyAsync(int userId, VerificationStatus status, bool pending = false)
    {
        var list = await _api.GetAsync<List<UserSummaryDto>>("api/admin/users?search=");
        var user = list.Data?.FirstOrDefault(u => u.UserId == userId);
        if (user is null)
        {
            TempData["StatusMessage"] = "That user could not be found.";
            return RedirectToPage(new { pending });
        }

        var res = await _api.PutAsync<UserSummaryDto>($"api/manager/users/{userId}", new ManageUpdateUserDto
        {
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Bio = user.Bio,
            CurrentLocation = user.CurrentLocation,
            IsActive = user.IsActive,
            VerificationStatus = status
        });
        TempData["StatusMessage"] = res.Success
            ? $"{user.FullName} is now {(status == VerificationStatus.Verified ? "a verified guide" : "marked as rejected")}."
            : res.Message;
        return RedirectToPage(new { pending });
    }

    public async Task<IActionResult> OnPostChangeRoleAsync(int userId, UserRole newRole)
    {
        var res = await _api.PostAsync<bool>($"api/admin/users/{userId}/role?newRole={newRole}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }
}
