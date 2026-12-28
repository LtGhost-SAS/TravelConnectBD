using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Manager;

[Authorize(Roles = "Manager,Admin")]
public class DashboardModel : PageModel
{
    private readonly ApiClient _api;

    public DashboardModel(ApiClient api) => _api = api;

    public List<UserSummaryDto> Users { get; set; } = new();
    public string? Search { get; set; }
    public UserRole? FilterRole { get; set; }

    [BindProperty]
    public ManageCreateUserDto NewUser { get; set; } = new();

    public async Task OnGetAsync(string? search, UserRole? role)
    {
        Search = search;
        FilterRole = role;
        var res = await _api.GetAsync<List<UserSummaryDto>>($"api/manager/users?search={Uri.EscapeDataString(search ?? "")}&role={role}");
        if (res.Success && res.Data is not null) Users = res.Data;
    }

    public async Task<IActionResult> OnPostCreateUserAsync()
    {
        var res = await _api.PostAsync<UserSummaryDto>("api/manager/users", NewUser);
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleStatusAsync(int userId, bool isActive)
    {
        var res = await _api.PostAsync<bool>($"api/manager/users/{userId}/status?isActive={isActive}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateUserAsync(int userId, string fullName, string? phoneNumber, string? bio, string? currentLocation, bool isActive)
    {
        var res = await _api.PutAsync<UserSummaryDto>($"api/manager/users/{userId}", new ManageUpdateUserDto
        {
            FullName = fullName,
            PhoneNumber = phoneNumber,
            Bio = bio,
            CurrentLocation = currentLocation,
            IsActive = isActive
        });
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteUserAsync(int userId)
    {
        var res = await _api.DeleteAsync<bool>($"api/manager/users/{userId}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }
}
