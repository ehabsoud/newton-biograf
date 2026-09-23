namespace NewtonsBiograf.API.DTOs;

// Represents booking information returned when a customer retrieves their bookings
public class CustomerBookingDto
{
    public int Id { get; set; }
    public DateTime BookingDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int ShowtimeId { get; set; }
}