using System.Text.Json.Serialization;

namespace NewtonsBiograf.API.Models;

public class Seat
{
    public int Id { get; set; }
    public int RowNumber { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string SeatType { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
    public int AuditoriumId { get; set; }

    [JsonIgnore]
    public Auditorium Auditorium { get; set; } = null!;

    public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
}
