using Microsoft.OpenApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.FileProviders;
using RealEstate.Infrastructure;
using RealEstate.Infrastructure.Storage;
using RealEstate.Infrastructure.Persistence;
using RealEstate.Application;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var jwtKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT secret key is not configured.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "South Window Real Estate API",
        Version = "v1",
        Description = "ASP.NET Core 10 Web API for South Window Real Estate Portal"
    });
});

var app = builder.Build();
var uploadRoot = FileStorageService.ResolveUploadRoot(builder.Configuration);
Directory.CreateDirectory(uploadRoot);

// Keep request-time database/storage exceptions from terminating the API host.
// The full exception is logged for developers; clients receive a small safe response.
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    context.RequestServices.GetRequiredService<ILoggerFactory>()
        .CreateLogger("ApiUnhandledException")
        .LogError(exception, "Unhandled API request failure for {Path}.", context.Request.Path);
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await context.Response.WriteAsJsonAsync(new { message = "The request could not be completed. Please try again." });
}));

app.Lifetime.ApplicationStopping.Register(() => app.Logger.LogWarning("RealEstate.API is shutting down."));
app.Lifetime.ApplicationStopped.Register(() => app.Logger.LogWarning("RealEstate.API has stopped."));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "South Window API v1");
        options.RoutePrefix = "swagger";
    });

    await DbSeeder.SeedAsync(app.Services);
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadRoot),
    RequestPath = "/uploads"
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
