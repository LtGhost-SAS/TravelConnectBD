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

    public async Task OnGetAsync(string? search)
    {
        Search = search;
        var res = await _api.GetAsync<List<UserSummaryDto>>($"api/admin/users?search={Uri.EscapeDataString(search ?? "")}");
        if (res.Success && res.Data is not null) Users = res.Data;
    }

    public async Task<IActionResult> OnPostChangeRoleAsync(int userId, UserRole newRole)
    {
        var res = await _api.PostAsync<bool>($"api/admin/users/{userId}/role?newRole={newRole}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }
}
