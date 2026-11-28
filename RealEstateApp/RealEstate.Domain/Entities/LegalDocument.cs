using RealEstate.Domain.Enums;

namespace RealEstate.Domain.Entities;

/// <summary>
/// Tracks legal verification documents (Title Deed, Mutation, Khatiyan, NOC, Tax Receipt, Building Plan).
/// </summary>
public class LegalDocument
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property? Property { get; set; }

    public string DocumentName { get; set; } = string.Empty;
    public string? FileUrl { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
}
