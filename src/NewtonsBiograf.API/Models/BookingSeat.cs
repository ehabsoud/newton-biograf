namespace NewtonsBiograf.API.Models;

public class BookingSeat
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public int SeatId { get; set; }

    public decimal Price { get; set; }

    public Booking Booking { get; set; } = null!;

    public Seat Seat { get; set; } = null!;

    public int ShowtimeId { get; set; }

    public bool IsActive { get; set; } = true;
}