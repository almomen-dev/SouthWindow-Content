using System.ComponentModel.DataAnnotations;

namespace RealEstate.Web.ViewModels;

public class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    [Required, StringLength(150, MinimumLength = 2)] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Phone] public string? PhoneNumber { get; set; }
    [Required, MinLength(6), DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
    [Required] public string Role { get; set; } = "Buyer";
    [StringLength(100)] public string City { get; set; } = "Dhaka";
}

public class AuthApiResponse
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "Buyer";
}

public class HomePageViewModel
{
    public bool ApiUnavailable { get; set; }
    public HashSet<int> FollowedLocationIds { get; set; } = [];
    public List<HomePropertyViewModel> Properties { get; set; } = [];
    public List<HomeTypeViewModel> Types { get; set; } = [];
    public List<HomeLocationViewModel> Locations { get; set; } = [];
    public List<HomeTestimonialViewModel> Testimonials { get; set; } = [];
}

public class HomePropertyViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ListingType { get; set; } = string.Empty;
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int SizeSqft { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string? Image { get; set; }
}

public class HomeTypeViewModel { public int Id { get; set; } public string Name { get; set; } = string.Empty; public int Count { get; set; } }
public class HomeLocationViewModel { public int Id { get; set; } public string AreaName { get; set; } = string.Empty; public int Listings { get; set; } }
public class AreaGuideViewModel
{
    public string AreaName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = "/assets/area.avif";
    public bool ApiUnavailable { get; set; }
    public int TotalListings { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public List<HomePropertyViewModel> Properties { get; set; } = [];
}
public sealed class BuyerAreaAlertViewModel { public int Id { get; set; } public int LocationId { get; set; } public string Area { get; set; } = string.Empty; }
public class HomeTestimonialViewModel { public string AuthorName { get; set; } = string.Empty; public string LocationName { get; set; } = string.Empty; public string ReviewText { get; set; } = string.Empty; public int Rating { get; set; } }

public class PropertyListViewModel
{
    public bool ApiUnavailable { get; set; }
    public List<HomePropertyViewModel> Items { get; set; } = [];
    public int Total { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public string? Search { get; set; }
    public string? Area { get; set; }
    public int? PropertyTypeId { get; set; }
    public string? ListingType { get; set; }
    public int? Bedrooms { get; set; }
    public int? Bathrooms { get; set; }
    public int? MinSqft { get; set; }
    public int? MaxSqft { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public List<PropertyTypeOptionViewModel> PropertyTypes { get; set; } = [];
}

public class PropertyTypeOptionViewModel { public int Id { get; set; } public string Name { get; set; } = string.Empty; }

public class PropertyDetailsViewModel : HomePropertyViewModel
{
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int ParkingSpaces { get; set; }
    public List<string> Images { get; set; } = [];
    public string ConditionStatus { get; set; } = string.Empty;
    public string PriceType { get; set; } = string.Empty;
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
    public string? BrochureUrl { get; set; }
    public string? VideoOrTourUrl { get; set; }
    public bool IsSold { get; set; }
    public decimal? SoldPrice { get; set; }
    public List<PropertyLegalDocumentViewModel> LegalDocuments { get; set; } = [];
    public List<PropertyPriceHistoryViewModel> PriceHistory { get; set; } = [];
    public List<PropertyTimelineEventViewModel> Timeline { get; set; } = [];
    public List<PropertyReviewViewModel> Reviews { get; set; } = [];
    public List<HomePropertyViewModel> SimilarProperties { get; set; } = [];
}

public class PropertyLegalDocumentViewModel { public string DocumentName { get; set; } = string.Empty; public string Status { get; set; } = string.Empty; public string? FileUrl { get; set; } }
public class PropertyPriceHistoryViewModel { public decimal Price { get; set; } public decimal? PreviousPrice { get; set; } public DateTime RecordedAt { get; set; } public string? ChangeNote { get; set; } }
public class PropertyTimelineEventViewModel { public string EventType { get; set; } = string.Empty; public string Title { get; set; } = string.Empty; public string Description { get; set; } = string.Empty; public string ActorName { get; set; } = string.Empty; public DateTime EventDate { get; set; } }
public class PropertyReviewViewModel { public int Id { get; set; } public int OverallRating { get; set; } public decimal LocationRating { get; set; } public decimal ValueRating { get; set; } public decimal ConditionRating { get; set; } public decimal LegalRating { get; set; } public string Comment { get; set; } = string.Empty; public string? SellerReply { get; set; } public int HelpfulCount { get; set; } public DateTime CreatedAt { get; set; } }

public class PropertyCompareViewModel
{
    public List<PropertyDetailsViewModel> Properties { get; set; } = [];
    public bool ApiUnavailable { get; set; }
}
