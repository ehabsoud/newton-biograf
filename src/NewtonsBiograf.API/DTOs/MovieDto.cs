using System.ComponentModel.DataAnnotations;

namespace NewtonsBiograf.API.DTOs;

public class MovieDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters.")]
    public string Title { get; set; }

    [StringLength(2000, ErrorMessage = "Description can be at most 2000 characters.")]
    public string Description { get; set; }

    [Required(ErrorMessage = "Duration is required.")]
    [Range(1, 600, ErrorMessage = "Duration must be between 1 and 600 minutes.")]
    public int DurationMinutes { get; set; }

    [Required(ErrorMessage = "Genre is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Genre must be between 1 and 100 characters.")]
    public string Genre { get; set; }

    [Required(ErrorMessage = "Release date is required.")]
    [Range(typeof(DateTime), "1900-01-01", "2100-01-01", ErrorMessage = "Release date must be a valid date between 1900 and 2100.")]
    public DateTime ReleaseDate { get; set; }

    [Required(ErrorMessage = "Age rating is required.")]
    [Range(0, 18, ErrorMessage = "Age rating must be between 0 and 18.")]
    public int AgeRating { get; set; }
}
