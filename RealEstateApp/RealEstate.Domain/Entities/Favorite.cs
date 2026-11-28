namespace RealEstate.Domain.Entities;

public class Favorite
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;

    public int PropertyId { get; set; }
    public Property? Property { get; set; }

    public bool PriceAlertEnabled { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
