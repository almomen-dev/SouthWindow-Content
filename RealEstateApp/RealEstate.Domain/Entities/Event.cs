namespace RealEstate.Domain.Entities;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string? BannerImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
}
