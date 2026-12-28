using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.ViewComponents;

/// <summary>Bell icon in the top bar that shows how many notifications are unread.</summary>
public class NotificationBellViewComponent : ViewComponent
{
    private readonly ApiClient _api;

    public NotificationBellViewComponent(ApiClient api) => _api = api;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var unread = 0;
        if (HttpContext.User.Identity?.IsAuthenticated == true)
        {
            try
            {
                var res = await _api.GetAsync<int>("api/notifications/unread-count");
                if (res.Success) unread = res.Data;
            }
            catch (HttpRequestException)
            {
                // API not reachable: show the bell without a count instead of breaking every page.
            }
        }

        return View(unread);
    }
}
