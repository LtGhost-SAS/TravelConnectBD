using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.TourGuide;

[Authorize(Roles = "TourGuide")]
public class DashboardModel : PageModel
{
    private readonly ApiClient _api;

    public DashboardModel(ApiClient api) => _api = api;

    public List<TourDto> MyTours { get; set; } = new();
    public List<DestinationDto> Destinations { get; set; } = new();

    [BindProperty]
    public CreateTourDto NewTour { get; set; } = new() { TourDate = DateTime.Today.AddDays(14), MaximumParticipants = 15 };

    [BindProperty]
    public CreateTourDto EditTour { get; set; } = new();

    public async Task OnGetAsync()
    {
        var destRes = await _api.GetAsync<List<DestinationDto>>("api/destinations");
        if (destRes.Success && destRes.Data is not null) Destinations = destRes.Data;

        var res = await _api.GetAsync<List<TourDto>>("api/tours/guide/my");
        if (res.Success && res.Data is not null) MyTours = res.Data;
    }

    public async Task<IActionResult> OnPostCreateTourAsync()
    {
        var res = await _api.PostAsync<TourDto>("api/tours", NewTour);
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateTourAsync(int tourId)
    {
        var res = await _api.PutAsync<TourDto>($"api/tours/{tourId}", EditTour);
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostHandleParticipantAsync(int tourId, int participantUserId, bool approve)
    {
        var res = await _api.PostAsync<bool>($"api/tours/{tourId}/participants/{participantUserId}/handle?approve={approve}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCancelTourAsync(int tourId)
    {
        var res = await _api.PostAsync<bool>($"api/tours/{tourId}/cancel");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteTourAsync(int tourId)
    {
        var res = await _api.DeleteAsync<bool>($"api/tours/{tourId}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }
}
