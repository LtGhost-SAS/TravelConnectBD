using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Tours;

public class IndexModel : PageModel
{
    private readonly ApiClient _api;

    public IndexModel(ApiClient api) => _api = api;

    public List<TourDto> Tours { get; set; } = new();
    public List<DestinationDto> Destinations { get; set; } = new();
    public int? DestinationId { get; set; }
    public string? Query { get; set; }

    public async Task OnGetAsync(string? query, int? destinationId)
    {
        Query = query;
        DestinationId = destinationId;

        var destRes = await _api.GetAsync<List<DestinationDto>>("api/destinations");
        if (destRes.Success && destRes.Data is not null) Destinations = destRes.Data;

        var res = await _api.GetAsync<List<TourDto>>($"api/tours?query={Uri.EscapeDataString(query ?? "")}&destinationId={destinationId}");
        if (res.Success && res.Data is not null) Tours = res.Data;
    }
}
