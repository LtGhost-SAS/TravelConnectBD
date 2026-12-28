using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Groups;

public class IndexModel : PageModel
{
    private readonly ApiClient _api;

    public IndexModel(ApiClient api) => _api = api;

    public List<GroupDto> Groups { get; set; } = new();
    public List<DestinationDto> Destinations { get; set; } = new();
    public string? Query { get; set; }
    public int? DestinationId { get; set; }
    public int? CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    [BindProperty]
    public CreateGroupDto NewGroup { get; set; } = new();

    public async Task OnGetAsync(string? query, int? destinationId)
    {
        Query = query;
        DestinationId = destinationId;
        var destRes = await _api.GetAsync<List<DestinationDto>>("api/destinations");
        if (destRes.Success && destRes.Data is not null) Destinations = destRes.Data;

        var res = await _api.GetAsync<List<GroupDto>>($"api/groups?query={Uri.EscapeDataString(query ?? "")}&destinationId={destinationId}");
        if (res.Success && res.Data is not null) Groups = res.Data;
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var res = await _api.PostAsync<GroupDto>("api/groups", NewGroup);
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }
}
