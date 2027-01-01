using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.ViewComponents;

public class InboxBadgeViewComponent : ViewComponent
{
    private readonly ApiClient _api;

    public InboxBadgeViewComponent(ApiClient api) => _api = api;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var unread = 0;
        if (HttpContext.User.Identity?.IsAuthenticated == true)
        {
            try
            {
                var res = await _api.GetAsync<List<ConversationSummaryDto>>("api/inbox/conversations");
                if (res.Success && res.Data is not null)
                {
                    unread = res.Data.Sum(c => c.UnreadCount);
                }
            }
            catch (HttpRequestException)
            {
                // Ignore if API is temporarily unreachable
            }
        }

        return View(unread);
    }
}
