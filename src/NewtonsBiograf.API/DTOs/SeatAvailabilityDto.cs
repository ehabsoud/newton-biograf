namespace NewtonsBiograf.API.DTOs;

// Represents seat availability for a specific showtime
public class SeatAvailabilityDto
{
    public int Id { get; set; }
    public int RowNumber { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string SeatType { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public decimal Price { get; set; }
}