using System.Text.Json.Serialization;

namespace NewtonsBiograf.API.Models;

public enum SeatType
{
    Standard,
    VIP
}

public class Seat
{
    public int Id { get; set; }
    public int RowNumber { get; set; }
    public SeatType Type { get; set; }
    public int SeatNumber { get; set; }
    public bool IsAvailable { get; set; } = true;

    public int AuditoriumId { get; set; }

    [JsonIgnore]
    public Auditorium Auditorium { get; set; } = null!;

    public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
}
