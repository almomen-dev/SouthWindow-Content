using Microsoft.AspNetCore.Authentication.Cookies;
using RealEstate.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "SouthWindow.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// Use the API's HTTPS endpoint directly so bearer Authorization headers are not
// discarded by HttpClient when the API redirects its HTTP endpoint to HTTPS.
// The localhost fallback is for local development only; deployed Web instances
// must be configured with the reachable API service URL.
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"];
if (string.IsNullOrWhiteSpace(apiBaseUrl))
{
    if (!builder.Environment.IsDevelopment())
        throw new InvalidOperationException("Configure ApiSettings:BaseUrl (ApiSettings__BaseUrl) with the deployed API URL before starting the Web app.");

    apiBaseUrl = "https://localhost:7174/";
}
builder.Services.AddHttpClient<ApiClient>(client => client.BaseAddress = new Uri(apiBaseUrl));

var app = builder.Build();

app.Lifetime.ApplicationStopping.Register(() => app.Logger.LogWarning("RealEstate.Web is shutting down."));
app.Lifetime.ApplicationStopped.Register(() => app.Logger.LogWarning("RealEstate.Web has stopped."));

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
