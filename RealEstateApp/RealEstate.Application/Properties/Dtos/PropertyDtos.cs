using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.Properties.Dtos;

public record PropertySearchDto(string? Search, string? Area, int? PropertyTypeId, string? ListingType,
    decimal? MinPrice, decimal? MaxPrice, int? Bedrooms, int? Bathrooms, int? MinSqft, int? MaxSqft, int Page = 1, int PageSize = 12);
public record PropertyListDto(int Id, string Title, decimal Price, string ListingType, int Bedrooms,
    int Bathrooms, int SizeSqft, string Type, string Area, string? Image);
public record PropertyDetailsDto(int Id, string Title, string Description, decimal Price, string ListingType,
    int Bedrooms, int Bathrooms, int ParkingSpaces, int SizeSqft, string Address, string Type,
    string Area, string City, IReadOnlyList<string> Images,
    string ConditionStatus, string PriceType, string? FloorLevel, string? TotalFloors,
    bool HasBalcony, bool HasGarden, bool HasPool, bool HasSecurity, bool HasElevator,
    bool IsFurnished, bool HasParking, bool HasCctv, string? BrochureUrl, string? VideoOrTourUrl,
    bool IsSold, decimal? SoldPrice, IReadOnlyList<PropertyLegalDocumentDto> LegalDocuments,
    IReadOnlyList<PropertyPriceHistoryDto> PriceHistory, IReadOnlyList<PropertyTimelineEventDto> Timeline);
public record PropertyLegalDocumentDto(string DocumentName, string Status, string? FileUrl);
public record PropertyPriceHistoryDto(decimal Price, decimal? PreviousPrice, DateTime RecordedAt, string? ChangeNote);
public record PropertyTimelineEventDto(string EventType, string Title, string Description, string ActorName, DateTime EventDate);
public record PagedResultDto<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);
public class SavePropertyDto
{
    [Required, StringLength(200)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(4000)] public string Description { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int PropertyTypeId { get; set; }
    [Range(1, int.MaxValue)] public int LocationId { get; set; }
    [Required] public string ListingType { get; set; } = "ForSale";
    [Required] public string ConditionStatus { get; set; } = "ReadyToMove";
    [Required] public string Address { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    [Range(0, 50)] public int Bedrooms { get; set; }
    [Range(0, 50)] public int Bathrooms { get; set; }
    [Range(0, 50)] public int ParkingSpaces { get; set; }
    [Range(1, 1000000)] public int SizeSqft { get; set; }
    [Range(0, double.MaxValue)] public decimal Price { get; set; }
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
}
public record ModeratePropertyDto([Required] string Status, string? Note);
