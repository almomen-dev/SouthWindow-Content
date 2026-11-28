namespace RealEstate.Domain.Entities;

public class EventRegistration
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public Event? Event { get; set; }

    public string? UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string AreasOfInterest { get; set; } = string.Empty;
    public string RegistrationCode { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
