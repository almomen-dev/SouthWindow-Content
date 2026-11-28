using RealEstate.Domain.Enums;

namespace RealEstate.Domain.Entities;

public class TimelineEvent
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property? Property { get; set; }

    public TimelineEventType EventType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ActorName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
}
