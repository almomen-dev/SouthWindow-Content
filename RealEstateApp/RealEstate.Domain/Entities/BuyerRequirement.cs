using RealEstate.Domain.Enums;

namespace RealEstate.Domain.Entities;

public class BuyerRequirement
{
    public int Id { get; set; }
    public string BuyerId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;
    public int LocationId { get; set; }
    public Location? Location { get; set; }

    public int PropertyTypeId { get; set; }
    public PropertyType? PropertyType { get; set; }

    public decimal MinBudget { get; set; }
    public decimal? MaxBudget { get; set; }
    public int? Bedrooms { get; set; }
    public DateTime? PurchaseDeadline { get; set; }
    public string? AdditionalDetails { get; set; }

    public RequirementStatus Status { get; set; } = RequirementStatus.Active;
    public bool IsReported { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
