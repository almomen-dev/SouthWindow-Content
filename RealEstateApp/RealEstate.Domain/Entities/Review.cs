namespace RealEstate.Domain.Entities;

public class Review
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property? Property { get; set; }

    public string UserId { get; set; } = string.Empty;
    public int OverallRating { get; set; }
    public decimal LocationRating { get; set; }
    public decimal ValueRating { get; set; }
    public decimal ConditionRating { get; set; }
    public decimal LegalRating { get; set; }

    public string Comment { get; set; } = string.Empty;
    public string? SellerReply { get; set; }
    public int HelpfulCount { get; set; }
    public bool IsReported { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
