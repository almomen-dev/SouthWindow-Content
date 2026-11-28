using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.Auth.Dtos;

public record LoginRequestDto([Required, EmailAddress] string Email, [Required] string Password);
public record RegisterRequestDto([Required, StringLength(150, MinimumLength = 2)] string FullName,
    [Required, EmailAddress] string Email, [Phone] string? PhoneNumber,
    [Required, MinLength(6)] string Password, [Required] string Role, string City = "Dhaka");
public record AuthTokenDto(string AccessToken, string RefreshToken, DateTime ExpiresAt, string Email, string FullName, string Role);
public record RefreshTokenRequestDto([Required] string RefreshToken);
