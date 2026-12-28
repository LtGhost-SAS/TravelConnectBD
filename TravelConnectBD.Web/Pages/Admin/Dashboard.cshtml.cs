using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Admin;

[Authorize(Roles = "Admin")]
public class DashboardModel : PageModel
{
    private readonly ApiClient _api;

    public DashboardModel(ApiClient api) => _api = api;

    public PlatformStatsDto Stats { get; set; } = new();
    public List<ReportDto> Reports { get; set; } = new();
    public List<AuditLogDto> AuditLogs { get; set; } = new();

    [BindProperty]
    public ManageCreateUserDto NewUser { get; set; } = new() { Role = UserRole.Manager };

    public async Task OnGetAsync()
    {
        var statsRes = await _api.GetAsync<PlatformStatsDto>("api/admin/stats");
        if (statsRes.Success && statsRes.Data is not null) Stats = statsRes.Data;

        var reportsRes = await _api.GetAsync<List<ReportDto>>("api/admin/reports");
        if (reportsRes.Success && reportsRes.Data is not null) Reports = reportsRes.Data;

        var logsRes = await _api.GetAsync<List<AuditLogDto>>("api/admin/audit-logs?take=50");
        if (logsRes.Success && logsRes.Data is not null) AuditLogs = logsRes.Data;
    }

    public async Task<IActionResult> OnPostCreateUserAsync()
    {
        var res = await _api.PostAsync<UserSummaryDto>("api/admin/users", NewUser);
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateReportAsync(int reportId, ReportStatus status)
    {
        var res = await _api.PostAsync<bool>($"api/admin/reports/{reportId}/status?status={status}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }
}
