using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Common.Interfaces;
using RealEstate.Domain.Enums;
using RealEstate.Infrastructure.Persistence.Identity;

namespace RealEstate.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IWebHostEnvironment _environment;

    public AuthController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager,
        IJwtTokenService jwtTokenService, IWebHostEnvironment environment)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtTokenService = jwtTokenService;
        _environment = environment;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var accountType = request.Role.Trim();
        var sellerType = accountType.ToLowerInvariant() switch
        {
            "seller" => SellerType.DirectOwner,
            "broker" => SellerType.Broker,
            "developer" => SellerType.Developer,
            _ => SellerType.None
        };
        var role = sellerType == SellerType.None ? "Buyer" : "Seller";
        if (!await _roleManager.RoleExistsAsync(role))
        {
            var createdRole = await _roleManager.CreateAsync(new IdentityRole(role));
            if (!createdRole.Succeeded) return Problem("The account role could not be initialized.", statusCode: StatusCodes.Status500InternalServerError);
        }
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            FullName = request.FullName,
            City = request.City,
            SellerType = sellerType
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(error => error.Description) });

        var roleResult = await _userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return Problem("The account role could not be assigned.", statusCode: StatusCodes.Status500InternalServerError);
        }
        return Ok(await CreateResponseAsync(user, role));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
            return Unauthorized(new { message = "Email or password is incorrect." });
        if (user.AccountStatus != AccountStatus.Active)
            return Unauthorized(new { message = "This account is not active." });

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(await CreateResponseAsync(user, roles.FirstOrDefault() ?? "Buyer"));
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        // Always return the same response so account existence is not disclosed.
        var resetToken = user is null ? null : await _userManager.GeneratePasswordResetTokenAsync(user);
        if (_environment.IsDevelopment() && resetToken is not null)
            return Ok(new { message = "Password reset token generated for local development.", resetToken });
        return Ok(new { message = "If the account exists, password reset instructions will be sent." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null) return BadRequest(new { message = "Password reset could not be completed." });
        var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        return result.Succeeded ? NoContent() : BadRequest(new { errors = result.Errors.Select(e => e.Description) });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenRequest request)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == request.UserId);
        if (user is null || user.AccountStatus != AccountStatus.Active) return Unauthorized();
        var stored = await _userManager.GetAuthenticationTokenAsync(user, "RealEstate", "RefreshToken");
        var parts = stored?.Split('|', 2);
        if (parts is null || parts.Length != 2 || !CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(parts[0]), Encoding.UTF8.GetBytes(request.RefreshToken)) ||
            !DateTimeOffset.TryParse(parts[1], out var expires) || expires <= DateTimeOffset.UtcNow)
            return Unauthorized(new { message = "Refresh token is invalid or expired." });
        await _userManager.RemoveAuthenticationTokenAsync(user, "RealEstate", "RefreshToken");
        var roles = await _userManager.GetRolesAsync(user);
        return Ok(await CreateResponseAsync(user, roles.FirstOrDefault() ?? "Buyer"));
    }

    [HttpPost("revoke")]
    public async Task<IActionResult> Revoke(RefreshTokenRequest request)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == request.UserId);
        if (user is null) return NoContent();
        var stored = await _userManager.GetAuthenticationTokenAsync(user, "RealEstate", "RefreshToken");
        if (stored?.StartsWith(request.RefreshToken + "|", StringComparison.Ordinal) == true)
            await _userManager.RemoveAuthenticationTokenAsync(user, "RealEstate", "RefreshToken");
        return NoContent();
    }

    private async Task<AuthResponse> CreateResponseAsync(ApplicationUser user, string role)
    {
        var (accessToken, expiresAt) = _jwtTokenService.CreateAccessToken(user.Id, user.Email!, user.FullName, role);
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var refreshExpires = DateTimeOffset.UtcNow.AddDays(14);
        await _userManager.SetAuthenticationTokenAsync(user, "RealEstate", "RefreshToken", $"{refreshToken}|{refreshExpires:O}");
        return new AuthResponse(accessToken, refreshToken, user.Id, expiresAt, user.Email!, user.FullName, role);
    }
}

public record RegisterRequest(
    [Required, StringLength(150, MinimumLength = 2)] string FullName,
    [Required, EmailAddress] string Email,
    [Phone] string? PhoneNumber,
    [Required, MinLength(6)] string Password,
    [Required] string Role,
    [StringLength(100)] string City = "Dhaka");

public record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);
public record ForgotPasswordRequest([Required, EmailAddress] string Email);
public record ResetPasswordRequest([Required, EmailAddress] string Email, [Required] string Token,
    [Required, MinLength(6)] string NewPassword);
public record RefreshTokenRequest([Required] string UserId, [Required] string RefreshToken);
public record AuthResponse(string Token, string RefreshToken, string UserId, DateTime ExpiresAt, string Email, string FullName, string Role);
