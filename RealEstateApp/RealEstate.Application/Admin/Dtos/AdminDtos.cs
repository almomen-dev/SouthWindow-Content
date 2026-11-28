namespace RealEstate.Application.Admin.Dtos;

public record AdminDashboardDto(int TotalProperties, int TotalUsers, int PendingApprovals, int PublishedTestimonials);
public record AdminUserDto(string Id, string? Name, string? Email, string? Phone, string Role, bool LockedOut);
