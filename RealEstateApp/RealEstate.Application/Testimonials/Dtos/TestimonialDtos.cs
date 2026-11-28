using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.Testimonials.Dtos;

public record TestimonialDto(int Id, string AuthorName, string LocationName, string ReviewText, int Rating, DateTime CreatedAt);
public class SubmitTestimonialDto
{
    [Required, StringLength(120)] public string AuthorName { get; set; } = string.Empty;
    [Required, StringLength(120)] public string LocationName { get; set; } = string.Empty;
    [Required, StringLength(200)] public string PropertyName { get; set; } = string.Empty;
    [Range(1, 5)] public int Rating { get; set; } = 5;
    [Required, StringLength(2000)] public string ReviewText { get; set; } = string.Empty;
}
