using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.Buyer.Dtos;

public record BuyerPropertyDto(int PropertyId, string Title, decimal Price, string Area, string? Image, DateTime CreatedAt);
public record BuyerRequirementResultDto(int Id, string Title, string Area, string PropertyType, decimal MinBudget,
    decimal? MaxBudget, int? Bedrooms, string Status, DateTime CreatedAt);
public record VisitBookingDto(int Id, int PropertyId, string PropertyTitle, string Area, DateTime VisitDate, string TimeSlot, string Status);
public record BuyerDashboardDto(int FavoriteCount, int WatchlistCount, int ActiveAlertCount, int UpcomingVisitCount,
    IReadOnlyList<BuyerPropertyDto> Favorites, IReadOnlyList<BuyerPropertyDto> Watchlist);
public class CreateBuyerRequirementDto
{
    [Required, StringLength(180)] public string Title { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int LocationId { get; set; }
    [Range(1, int.MaxValue)] public int PropertyTypeId { get; set; }
    [Range(0, double.MaxValue)] public decimal MinBudget { get; set; }
    [Range(0, double.MaxValue)] public decimal? MaxBudget { get; set; }
    [Range(0, 20)] public int? Bedrooms { get; set; }
    public string? AdditionalDetails { get; set; }
}
public class CreateVisitBookingDto
{
    [Range(1, int.MaxValue)] public int PropertyId { get; set; }
    [Required] public DateTime VisitDate { get; set; }
    [Required, StringLength(60)] public string TimeSlot { get; set; } = string.Empty;
    [Phone, StringLength(30)] public string? Phone { get; set; }
}
public class CreateInquiryDto
{
    public int? PropertyId { get; set; }
    [Required, StringLength(150)] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, Phone] public string Phone { get; set; } = string.Empty;
    [Required, StringLength(160)] public string Subject { get; set; } = string.Empty;
    [Required, StringLength(3000)] public string Message { get; set; } = string.Empty;
}
