namespace NewtonsBiograf.API.Models;

public class Seat
{
    public int Id { get; set; }

    public string SeatNumber { get; set; } = string.Empty;

    public string SeatType { get; set; } = string.Empty;

    public int AuditoriumId { get; set; }

    public Auditorium Auditorium { get; set; } = null!;

    public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
}