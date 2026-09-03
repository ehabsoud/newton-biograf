using System.ComponentModel.DataAnnotations;

namespace NewtonsBiograf.API.DTOs;

// Data required to create a new booking
public class CreateBookingDto
{
    [Required]
    public int ShowtimeId { get; set; }

    [Required]
    [MinLength(1)]
    public List<int> SeatIds { get; set; } = new();
}