namespace NewtonsBiograf.API.Models;

public class Booking
{
    public int Id { get; set; }

    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    public string Status { get; set; } = "Confirmed";

    public string UserId { get; set; } = string.Empty;

    public User User { get; set; } = null!;

    public int ShowtimeId { get; set; }

    public Showtime Showtime { get; set; } = null!;

    public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
}