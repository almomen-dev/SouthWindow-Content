namespace RealEstate.Web.ViewModels;

public sealed class BuyerDashboardViewModel
{
    public int FavoriteCount { get; set; }
    public int WatchlistCount { get; set; }
    public int ActiveAlertCount { get; set; }
    public int UpcomingVisitCount { get; set; }
}

public sealed class SellerDashboardViewModel
{
    public int TotalListings { get; set; }
    public int TotalViews { get; set; }
    public int InquiryCount { get; set; }
    public int PendingBookings { get; set; }
    public List<SellerListingViewModel> RecentListings { get; set; } = [];
    public List<SellerListingViewModel> ChartListings { get; set; } = [];
    public List<SellerVisitViewModel> UpcomingVisits { get; set; } = [];
}

public sealed class SellerListingViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Status { get; set; } = string.Empty;
    public int ViewsCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string? Image { get; set; }
    public string? BrochureUrl { get; set; }
    public string? VideoOrTourUrl { get; set; }
}

public sealed class SellerVisitViewModel
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string PropertyTitle { get; set; } = string.Empty;
    public string VisitorName { get; set; } = string.Empty;
    public string VisitorEmail { get; set; } = string.Empty;
    public string VisitorPhone { get; set; } = string.Empty;
    public DateTime VisitDate { get; set; }
    public string TimeSlot { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public sealed class SellerInquiryViewModel
{
    public int Id { get; set; }
    public int? PropertyId { get; set; }
    public string PropertyTitle { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class SellerMediaUploadViewModel
{
    public List<SellerListingViewModel> Listings { get; set; } = [];
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue, ErrorMessage = "Choose a listing first.")]
    public int PropertyId { get; set; }
    public string AssetType { get; set; } = "brochure";
    public Microsoft.AspNetCore.Http.IFormFile? File { get; set; }
    public List<Microsoft.AspNetCore.Http.IFormFile> Photos { get; set; } = [];
}

public sealed class SellerPerformanceViewModel
{
    public int TotalListings { get; set; }
    public int ApprovedListings { get; set; }
    public int PendingListings { get; set; }
    public int TotalViews { get; set; }
    public int TotalLeads { get; set; }
    public int AverageViewsPerListing => TotalListings == 0 ? 0 : (int)Math.Round((double)TotalViews / TotalListings);
    public List<SellerPerformanceListingViewModel> Listings { get; set; } = [];
}

public sealed class SellerPerformanceListingViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int Views { get; set; }
    public int Leads { get; set; }
    public decimal Price { get; set; }
}

public class SellerCreateListingViewModel
{
    public bool ApiUnavailable { get; set; }
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(200)]
    public string Title { get; set; } = string.Empty;
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(4000)]
    public string Description { get; set; } = string.Empty;
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)] public int PropertyTypeId { get; set; }
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)] public int LocationId { get; set; }
    [System.ComponentModel.DataAnnotations.Required] public string ListingType { get; set; } = "ForSale";
    [System.ComponentModel.DataAnnotations.Required] public string ConditionStatus { get; set; } = "ReadyToMove";
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(300)] public string Address { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    [System.ComponentModel.DataAnnotations.Range(0, 50)] public int Bedrooms { get; set; }
    [System.ComponentModel.DataAnnotations.Range(0, 50)] public int Bathrooms { get; set; }
    [System.ComponentModel.DataAnnotations.Range(0, 50)] public int ParkingSpaces { get; set; }
    [System.ComponentModel.DataAnnotations.Range(1, 1000000)] public int SizeSqft { get; set; }
    [System.ComponentModel.DataAnnotations.Range(typeof(decimal), "0", "999999999999999")] public decimal Price { get; set; }
    public string PriceType { get; set; } = "FixedPrice";
    public string PaymentPlan { get; set; } = "FullPayment";
    public decimal? DownPayment { get; set; }
    public decimal? MonthlyRent { get; set; }
    public decimal? SecurityDeposit { get; set; }
    public string? FloorLevel { get; set; }
    public string? TotalFloors { get; set; }
    public bool HasBalcony { get; set; }
    public bool HasGarden { get; set; }
    public bool HasPool { get; set; }
    public bool HasSecurity { get; set; }
    public bool HasElevator { get; set; }
    public bool IsFurnished { get; set; }
    public bool HasParking { get; set; }
    public bool HasCctv { get; set; }
    public List<Microsoft.AspNetCore.Http.IFormFile> Photos { get; set; } = [];
    public Microsoft.AspNetCore.Http.IFormFile? Brochure { get; set; }
    public Microsoft.AspNetCore.Http.IFormFile? TourVideo { get; set; }
    public List<PropertyTypeOptionViewModel> PropertyTypes { get; set; } = [];
    public List<LocationOptionViewModel> Locations { get; set; } = [];
}

public sealed class SellerEditListingViewModel : SellerCreateListingViewModel
{
    public int Id { get; set; }
}

public sealed class SellerProfileViewModel
{
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(150, MinimumLength = 2)] public string FullName { get; set; } = string.Empty;
    [System.ComponentModel.DataAnnotations.EmailAddress] public string Email { get; set; } = string.Empty;
    [System.ComponentModel.DataAnnotations.Phone, System.ComponentModel.DataAnnotations.StringLength(30)] public string? Phone { get; set; }
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(100)] public string City { get; set; } = string.Empty;
    [System.ComponentModel.DataAnnotations.StringLength(1000)] public string? Bio { get; set; }
    public bool IsVerified { get; set; }
}

public sealed class LocationOptionViewModel
{
    public int Id { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}

public sealed class AdminDashboardViewModel
{
    public int TotalProperties { get; set; }
    public int TotalUsers { get; set; }
    public int PendingApprovals { get; set; }
    public int PublishedTestimonials { get; set; }
    public List<AdminPropertyStatusViewModel> Properties { get; set; } = [];
}

public sealed class AdminPropertyStatusViewModel
{
    public string Status { get; set; } = string.Empty;
}
