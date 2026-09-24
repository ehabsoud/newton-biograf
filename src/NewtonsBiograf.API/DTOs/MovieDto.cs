using System.ComponentModel.DataAnnotations;

namespace NewtonsBiograf.API.DTOs;

public class MovieDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters.")]
    public required string Title { get; set; }

    [StringLength(2000, ErrorMessage = "Description can be at most 2000 characters.")]
    public required string Description { get; set; }

    [Required(ErrorMessage = "Duration is required.")]
    [Range(1, 600, ErrorMessage = "Duration must be between 1 and 600 minutes.")]
    public int DurationMinutes { get; set; }

    [Required(ErrorMessage = "Genre is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Genre must be between 1 and 100 characters.")]
    public required string Genre { get; set; }

    [Required(ErrorMessage = "Age rating is required.")]
    [Range(0, 18, ErrorMessage = "Age rating must be between 0 and 18.")]
    public int AgeRating { get; set; }
    
    // Optional - set when the movie was created via TMDB search, or added/edited manually.
    public string? PosterUrl { get; set; }
}
