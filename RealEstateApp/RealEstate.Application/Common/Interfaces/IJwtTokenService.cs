namespace RealEstate.Application.Common.Interfaces;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) CreateAccessToken(string userId, string email, string fullName, string role);
}
