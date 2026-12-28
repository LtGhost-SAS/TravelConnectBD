using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Account;

public class LoginModel : PageModel
{
    private readonly ApiClient _api;

    public LoginModel(ApiClient api) => _api = api;

    public string ApiBaseUrl => _api.ApiBaseUrl;

    [BindProperty]
    public LoginRequestDto Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        var result = await _api.PostAsync<AuthResponseDto>("api/auth/login", Input);
        if (!result.Success || result.Data is null)
        {
            ErrorMessage = result.Message;
            return Page();
        }

        await SignInCookieAsync(HttpContext, result.Data);
        return LocalRedirect(returnUrl ?? "/");
    }

    public static async Task SignInCookieAsync(HttpContext httpContext, AuthResponseDto auth)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, auth.User.UserId.ToString()),
            new(ClaimTypes.Email, auth.User.Email),
            new(ClaimTypes.Name, auth.User.FullName),
            new(ClaimTypes.Role, auth.User.Role.ToString()),
            new("JwtToken", auth.Token)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = auth.ExpiresAt
            });
    }
}
