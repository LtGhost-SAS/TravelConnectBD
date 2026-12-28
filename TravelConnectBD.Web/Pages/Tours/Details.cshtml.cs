using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Tours;

public class DetailsModel : PageModel
{
    private readonly ApiClient _api;

    public DetailsModel(ApiClient api) => _api = api;

    public TourDto? Tour { get; set; }
    public string ApiBaseUrl => _api.ApiBaseUrl;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var res = await _api.GetAsync<TourDto>($"api/tours/{id}");
        if (!res.Success || res.Data is null)
        {
            TempData["StatusMessage"] = res.Message;
            return RedirectToPage("/Tours/Index");
        }

        Tour = res.Data;
        return Page();
    }

    public async Task<IActionResult> OnPostParticipateAsync(int id)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var res = await _api.PostAsync<bool>($"api/tours/{id}/participate");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostCancelParticipationAsync(int id)
    {
        var res = await _api.PostAsync<bool>($"api/tours/{id}/cancel-participation");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage(new { id });
    }
}
