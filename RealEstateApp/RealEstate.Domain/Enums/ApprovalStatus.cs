namespace RealEstate.Domain.Enums;

/// <summary>
/// Controls admin moderation visibility so new seller listings require approval before going public.
/// </summary>
public enum ApprovalStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Flagged = 4
}
