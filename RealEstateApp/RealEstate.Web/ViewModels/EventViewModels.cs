using System.ComponentModel.DataAnnotations;

namespace RealEstate.Web.ViewModels;

public sealed class EventPageViewModel
{
    public List<EventListingViewModel> Events { get; set; } = [];
    public bool ApiUnavailable { get; set; }
}

public sealed class EventListingViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string? BannerImageUrl { get; set; }
    public int RegistrationCount { get; set; }
}

public sealed class EventRegistrationInputViewModel
{
    [Required, StringLength(150)] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, Phone] public string Phone { get; set; } = string.Empty;
    [StringLength(300)] public string AreasOfInterest { get; set; } = string.Empty;
}

public sealed class EventRegistrationResultViewModel
{
    public string RegistrationCode { get; set; } = string.Empty;
    public int EventId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string EventLocation { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
}
