using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Destinations;

public class DetailsModel : PageModel
{
    private readonly ApiClient _api;

    public DetailsModel(ApiClient api) => _api = api;

    public DestinationDto? Destination { get; set; }
    public List<TourDto> Tours { get; set; } = new();
    public string ApiBaseUrl => _api.ApiBaseUrl;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var res = await _api.GetAsync<DestinationDto>($"api/destinations/{id}");
        if (!res.Success || res.Data is null)
        {
            TempData["StatusMessage"] = res.Message;
            return RedirectToPage("/Destinations/Index");
        }

        Destination = res.Data;
        var tours = await _api.GetAsync<List<TourDto>>($"api/tours?destinationId={id}");
        if (tours.Success && tours.Data is not null) Tours = tours.Data;
        return Page();
    }
}
