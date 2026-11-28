namespace RealEstate.Domain.Entities;

public class Inquiry
{
    public int Id { get; set; }
    public int? PropertyId { get; set; }
    public Property? Property { get; set; }

    public string? SellerId { get; set; }
    public string? SenderUserId { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
