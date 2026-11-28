namespace RealEstate.Domain.Entities;

public class Watchlist
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;

    public int PropertyId { get; set; }
    public Property? Property { get; set; }

    public decimal InitialPrice { get; set; }
    public bool AlertEnabled { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
