namespace RealEstate.Domain.Entities;

public class PriceHistory
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property? Property { get; set; }

    public decimal Price { get; set; }
    public decimal? PreviousPrice { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    public string? ChangeNote { get; set; }
}
