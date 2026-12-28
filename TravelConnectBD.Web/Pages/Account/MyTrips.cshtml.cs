using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Account;

[Authorize]
public class MyTripsModel : PageModel
{
    private readonly ApiClient _api;

    public MyTripsModel(ApiClient api) => _api = api;

    public List<GroupDto> Groups { get; set; } = new();
    public List<TourDto> Tours { get; set; } = new();

    public async Task OnGetAsync()
    {
        var groups = await _api.GetAsync<List<GroupDto>>("api/groups/my");
        if (groups.Success && groups.Data is not null) Groups = groups.Data;

        var tours = await _api.GetAsync<List<TourDto>>("api/tours/my-participations");
        if (tours.Success && tours.Data is not null) Tours = tours.Data;
    }
}
