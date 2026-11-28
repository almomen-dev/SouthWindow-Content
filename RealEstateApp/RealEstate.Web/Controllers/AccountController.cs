using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using RealEstate.Web.Services;
using RealEstate.Web.ViewModels;

namespace RealEstate.Web.Controllers;

public class AccountController : Controller
{
    private readonly ApiClient _apiClient;
    public AccountController(ApiClient apiClient) => _apiClient = apiClient;

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);
        try
        {
            var auth = await _apiClient.LoginAsync(model);
            if (auth is null)
            {
                ModelState.AddModelError(string.Empty, "Email or password is incorrect.");
                return View(model);
            }
            await SignInAsync(auth, model.RememberMe);
            if (Url.IsLocalUrl(returnUrl))
            {
                var requiredRole = GetRequiredPortalRole(returnUrl);
                if (requiredRole is not null && !string.Equals(requiredRole, auth.Role, StringComparison.OrdinalIgnoreCase))
                    return RedirectToAction(nameof(AccessDenied), new { requiredRole });
                return Redirect(returnUrl!);
            }
            return RedirectToRoleHome(auth.Role);
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "The sign-in service is unavailable. Please try again shortly.");
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            var (auth, error) = await _apiClient.RegisterAsync(model);
            if (auth is null)
            {
                ModelState.AddModelError(string.Empty, error ?? "Registration failed.");
                return View(model);
            }
            await SignInAsync(auth, false);
            return RedirectToRoleHome(auth.Role);
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "The registration service is unavailable. Please try again shortly.");
            return View(model);
        }
    }

    public IActionResult ForgotPassword() => View();

    [HttpGet]
    public IActionResult AccessDenied(string? returnUrl = null, string? requiredRole = null)
    {
        requiredRole ??= GetRequiredPortalRole(returnUrl);
        ViewBag.RequiredRole = requiredRole;
        ViewBag.CurrentRole = User.FindFirstValue(ClaimTypes.Role) ?? "Guest";
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _apiClient.RevokeAsync(User);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task SignInAsync(AuthApiResponse auth, bool rememberMe)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, auth.UserId),
            new Claim(ClaimTypes.Name, auth.FullName),
            new Claim(ClaimTypes.Email, auth.Email),
            new Claim(ClaimTypes.Role, auth.Role),
            new Claim("ApiToken", auth.Token),
            new Claim("ApiRefreshToken", auth.RefreshToken),
            new Claim("ApiTokenExpiresAt", auth.ExpiresAt.ToUniversalTime().ToString("O"))
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = rememberMe });
    }

    private IActionResult RedirectToRoleHome(string role) => role switch
    {
        "Admin" => RedirectToAction("Dashboard", "Admin"),
        "Seller" => RedirectToAction("Dashboard", "Seller"),
        _ => RedirectToAction("Dashboard", "Buyer")
    };

    private static string? GetRequiredPortalRole(string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl)) return null;
        var path = returnUrl.Split('?', '#')[0].Trim('/');
        var controller = path.Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        return controller?.ToLowerInvariant() switch
        {
            "buyer" => "Buyer",
            "seller" => "Seller",
            "admin" => "Admin",
            _ => null
        };
    }
}
