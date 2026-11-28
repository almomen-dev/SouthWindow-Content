using Microsoft.AspNetCore.Identity;
using RealEstate.Domain.Enums;

namespace RealEstate.Infrastructure.Persistence.Identity;

/// <summary>
/// Extends IdentityUser with profile fields needed by Buyer, Seller, and Admin views.
/// Kept in Infrastructure so Domain stays free of Identity/EF dependencies.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string City { get; set; } = "Dhaka";
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }

    public SellerType SellerType { get; set; } = SellerType.None;
    public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;
    public bool IsVerified { get; set; }

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public int YearsOnPlatform { get; set; } = 1;
    public int ResponseRatePercent { get; set; } = 95;
    public string AvgReplyTimeText { get; set; } = "within 1 hour";
}
