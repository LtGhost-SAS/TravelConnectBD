using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Destinations;

public class IndexModel : PageModel
{
    private readonly ApiClient _api;

    public IndexModel(ApiClient api) => _api = api;

    public List<DestinationDto> Destinations { get; set; } = new();
    public string? Query { get; set; }
    public string? Division { get; set; }
    public string? Category { get; set; }
    public string ApiBaseUrl => _api.ApiBaseUrl;

    public async Task OnGetAsync(string? query, string? division, string? category)
    {
        Query = query;
        Division = division;
        Category = category;
        var url = $"api/destinations?query={Uri.EscapeDataString(query ?? "")}&division={Uri.EscapeDataString(division ?? "")}&category={Uri.EscapeDataString(category ?? "")}";
        var res = await _api.GetAsync<List<DestinationDto>>(url);
        if (res.Success && res.Data is not null)
        {
            Destinations = res.Data;
        }
    }
}
