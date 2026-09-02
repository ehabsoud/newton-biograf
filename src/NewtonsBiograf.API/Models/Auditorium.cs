namespace NewtonsBiograf.API.Models;


public class Auditorium
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public List<Seat> Seats { get; set; } = new ();
}