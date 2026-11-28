namespace RealEstate.Domain.Entities;

public class AreaSubscription
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;

    public int LocationId { get; set; }
    public Location? Location { get; set; }

    public string PropertyTypeFilter { get; set; } = "All";
    public string PriceRangeFilter { get; set; } = "All Prices";

    public bool EmailAlerts { get; set; } = true;
    public bool SmsAlerts { get; set; }
    public bool PushAlerts { get; set; } = true;
    public bool WeeklySummary { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
