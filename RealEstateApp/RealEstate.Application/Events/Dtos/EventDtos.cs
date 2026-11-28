using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.Events.Dtos;

public record EventDto(int Id, string Title, string Description, string Location, DateTime EventDate, string? BannerImageUrl, int RegistrationCount);
public class RegisterForEventDto
{
    [Required, StringLength(150)] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, Phone] public string Phone { get; set; } = string.Empty;
    public string AreasOfInterest { get; set; } = string.Empty;
}
public record EventRegistrationDto(string RegistrationCode, int EventId, string EventTitle, DateTime EventDate, string EventLocation, DateTime RegisteredAt);
