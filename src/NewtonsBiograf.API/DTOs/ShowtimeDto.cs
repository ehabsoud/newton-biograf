using System.ComponentModel.DataAnnotations;

namespace NewtonsBiograf.API.DTOs;

// Data transfer object used when creating or returning showtime data via the API.
// Keeps the API contract separate from the internal Showtime entity.
public class ShowtimeDto
{
    // Identifier of the showtime (set by the database, ignored on create)
    public int Id { get; set; }
    
    // The movie being shown. Must reference an existing Movie in the database.
    [Required(ErrorMessage = "Movie Id is required.")]
    public int MovieId { get; set; }
    
    // The auditorium where the showtime takes place. Must reference an existing Auditorium.
    [Required(ErrorMessage = "AuditoriumId is required.")]
    public int AuditoriumId { get; set; }

    // The date and time the showtime starts.
    [Required(ErrorMessage = "StartTime is required.")]
    public DateTime StartTime { get; set; }

    // Ticket price for this specific showtime.
    [Range(0.01, 10000, ErrorMessage = "BasePrice must be greater than 0.")]
    public decimal BasePrice { get; set; }
    
    // Populated only when reading showtimes (GET), not required when creating one (POST).
    public string? MovieTitle { get; set; }
    public string? AuditoriumName { get; set; }
}