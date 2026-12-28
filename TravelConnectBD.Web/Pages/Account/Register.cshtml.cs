using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly ApiClient _api;

    public RegisterModel(ApiClient api) => _api = api;

    public string ApiBaseUrl => _api.ApiBaseUrl;

    [BindProperty]
    public RegisterRequestDto Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var result = await _api.PostAsync<AuthResponseDto>("api/auth/register", Input);
        if (!result.Success || result.Data is null)
        {
            ErrorMessage = result.Errors.Count > 0 ? string.Join(" ", result.Errors) : result.Message;
            return Page();
        }

        await LoginModel.SignInCookieAsync(HttpContext, result.Data);
        return RedirectToPage("/Index");
    }
}
