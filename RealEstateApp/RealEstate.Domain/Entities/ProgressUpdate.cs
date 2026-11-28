namespace RealEstate.Domain.Entities;

public class ProgressUpdate
{
    public int Id { get; set; }
    public int DeveloperProjectId { get; set; }
    public DeveloperProject? DeveloperProject { get; set; }

    public string MilestoneDateText { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public int DisplayOrder { get; set; }
}
