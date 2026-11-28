using RealEstate.Domain.Enums;

namespace RealEstate.Domain.Entities;

public class DeveloperProject
{
    public int Id { get; set; }
    public string? DeveloperUserId { get; set; }

    public string ProjectName { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public string DeveloperName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    public ProjectProgressStatus Status { get; set; } = ProjectProgressStatus.UnderConstruction;
    public int OverallProgressPercent { get; set; }
    public string FoundationStatus { get; set; } = "Complete";
    public string StructureStatus { get; set; } = "In Progress";
    public string FinishingStatus { get; set; } = "Pending";
    public string ExpectedHandoverText { get; set; } = string.Empty;

    public ICollection<ProgressUpdate> Updates { get; set; } = new List<ProgressUpdate>();
}
