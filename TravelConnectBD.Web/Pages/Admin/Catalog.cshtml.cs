using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Admin;

[Authorize(Roles = "Admin")]
public class CatalogModel : PageModel
{
    private readonly ApiClient _api;

    public CatalogModel(ApiClient api) => _api = api;

    public List<DestinationDto> Destinations { get; set; } = new();

    [BindProperty]
    public CreateDestinationDto NewDestination { get; set; } = new();

    public async Task OnGetAsync()
    {
        var dest = await _api.GetAsync<List<DestinationDto>>("api/destinations");
        if (dest.Success && dest.Data is not null) Destinations = dest.Data;
    }

    public async Task<IActionResult> OnPostCreateDestinationAsync()
    {
        var res = await _api.PostAsync<DestinationDto>("api/destinations", NewDestination);
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateDestinationAsync(int destinationId)
    {
        var res = await _api.PutAsync<DestinationDto>($"api/destinations/{destinationId}", NewDestination);
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteDestinationAsync(int destinationId)
    {
        var res = await _api.DeleteAsync<bool>($"api/destinations/{destinationId}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }
}
