namespace NewtonsBiograf.API.Models;
public class Auditorium
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public ICollection<Seat> Seats { get; set; } = new List<Seat>();

    public ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>();

}