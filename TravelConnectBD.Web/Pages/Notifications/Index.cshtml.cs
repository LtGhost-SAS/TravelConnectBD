using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Notifications;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApiClient _api;

    public IndexModel(ApiClient api) => _api = api;

    public List<NotificationDto> Items { get; set; } = new();
    public bool UnreadOnly { get; set; }
    public int UnreadCount => Items.Count(n => !n.IsRead);

    public async Task OnGetAsync(bool unread = false)
    {
        UnreadOnly = unread;
        var res = await _api.GetAsync<List<NotificationDto>>($"api/notifications?unreadOnly={unread.ToString().ToLowerInvariant()}");
        if (res.Success && res.Data is not null)
        {
            Items = res.Data.OrderByDescending(n => n.CreatedAt).ToList();
        }
    }

    public async Task<IActionResult> OnPostReadAsync(int id, bool unread = false)
    {
        await _api.PostAsync<bool>($"api/notifications/{id}/read");
        return RedirectToPage(new { unread });
    }

    public async Task<IActionResult> OnPostReadAllAsync(bool unread = false)
    {
        var res = await _api.PostAsync<int>("api/notifications/read-all");
        TempData["StatusMessage"] = res.Success ? "All notifications marked as read." : res.Message;
        return RedirectToPage(new { unread });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id, bool unread = false)
    {
        var res = await _api.DeleteAsync<bool>($"api/notifications/{id}");
        TempData["StatusMessage"] = res.Success ? "Notification deleted." : res.Message;
        return RedirectToPage(new { unread });
    }

    public static (string Icon, string Css) Look(NotificationType type) => type switch
    {
        NotificationType.Tour => ("bi-signpost-2", "t-tour"),
        NotificationType.Booking => ("bi-ticket-perforated", "t-tour"),
        NotificationType.Group => ("bi-people", "t-group"),
        NotificationType.Social => ("bi-heart", "t-social"),
        NotificationType.Report => ("bi-flag", "t-report"),
        _ => ("bi-megaphone", "t-system")
    };

    public static string Ago(DateTime createdAtUtc)
    {
        var span = DateTime.UtcNow - createdAtUtc;
        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} min ago";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours} h ago";
        if (span.TotalDays < 7) return $"{(int)span.TotalDays} d ago";
        return createdAtUtc.ToLocalTime().ToString("MMM dd, yyyy");
    }
}
