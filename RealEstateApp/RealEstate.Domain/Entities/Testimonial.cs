using RealEstate.Domain.Enums;

namespace RealEstate.Domain.Entities;

public class Testimonial
{
    public int Id { get; set; }
    public string? UserId { get; set; }

    public string AuthorName { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public string PropertyName { get; set; } = string.Empty;
    public int Rating { get; set; } = 5;
    public string ReviewText { get; set; } = string.Empty;
    public DateTime? TransactionDate { get; set; }

    public string? MediaUrl { get; set; }
    public TestimonialMediaType MediaType { get; set; } = TestimonialMediaType.TextOnly;
    public bool IsAnonymous { get; set; }
    public bool IsVerifiedBuyer { get; set; }

    public ModerationStatus ModerationStatus { get; set; } = ModerationStatus.Pending;
    public string? RejectionReason { get; set; }
    public string? AdminNotes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
