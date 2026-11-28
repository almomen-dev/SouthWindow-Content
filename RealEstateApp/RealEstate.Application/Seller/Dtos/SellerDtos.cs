namespace RealEstate.Application.Seller.Dtos;

using RealEstate.Application.Properties.Dtos;

public record SellerDashboardDto(int TotalListings, int ApprovedListings, int PendingListings,
    int TotalViews, int InquiryCount, int PendingBookings, IReadOnlyList<PropertyListDto> RecentListings);
public record SellerProfileDto(string FullName, string Email, string? Phone, string City, string? Bio, bool IsVerified);
