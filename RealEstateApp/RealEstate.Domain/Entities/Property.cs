using RealEstate.Domain.Enums;

namespace RealEstate.Domain.Entities;

/// <summary>
/// Core property listing created by a seller and moderated by an admin.
/// </summary>
public class Property
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public int PropertyTypeId { get; set; }
    public PropertyType? PropertyType { get; set; }

    public int LocationId { get; set; }
    public Location? Location { get; set; }

    // Foreign key to ApplicationUser (configured in Infrastructure so Domain stays dependency-free)
    public string SellerId { get; set; } = string.Empty;

    public ListingType ListingType { get; set; } = ListingType.ForSale;
    public PropertyConditionStatus ConditionStatus { get; set; } = PropertyConditionStatus.ReadyToMove;

    // Location details
    public string Address { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    // Property specs
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int ParkingSpaces { get; set; }
    public int SizeSqft { get; set; }
    public string? FloorLevel { get; set; }
    public string? TotalFloors { get; set; }

    // Additional feature checkboxes from Add/Edit listing forms
    public bool HasBalcony { get; set; }
    public bool HasGarden { get; set; }
    public bool HasPool { get; set; }
    public bool HasSecurity { get; set; }
    public bool HasElevator { get; set; }
    public bool IsFurnished { get; set; }
    public bool HasParking { get; set; }
    public bool HasCctv { get; set; }

    // Pricing
    public decimal Price { get; set; }
    public PriceType PriceType { get; set; } = PriceType.FixedPrice;
    public PaymentPlan PaymentPlan { get; set; } = PaymentPlan.FullPayment;
    public decimal? DownPayment { get; set; }
    public decimal? MonthlyRent { get; set; }
    public decimal? SecurityDeposit { get; set; }

    // Media
    public string? BrochureUrl { get; set; }
    public int BrochureDownloadsCount { get; set; }
    public string? VideoOrTourUrl { get; set; }
    public string? FloorPlanUrl { get; set; }

    // Moderation & sales lifecycle
    public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;
    public string? AdminNotes { get; set; }
    public string? RejectionReason { get; set; }
    public string? LegalFlagType { get; set; }
    public string? LegalFlagDescription { get; set; }

    public bool IsFeatured { get; set; }
    public bool IsSold { get; set; }
    public decimal? SoldPrice { get; set; }
    public DateTime? SoldDate { get; set; }
    public int ViewsCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<PropertyImage> Images { get; set; } = new List<PropertyImage>();
    public ICollection<LegalDocument> LegalDocuments { get; set; } = new List<LegalDocument>();
    public ICollection<PriceHistory> PriceHistories { get; set; } = new List<PriceHistory>();
    public ICollection<TimelineEvent> TimelineEvents { get; set; } = new List<TimelineEvent>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<Watchlist> Watchlists { get; set; } = new List<Watchlist>();
    public ICollection<VisitBooking> VisitBookings { get; set; } = new List<VisitBooking>();
    public ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();
}
