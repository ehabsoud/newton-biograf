namespace NewtonsBiograf.API.DTOs;

public class BookingSeatDto
{
    public int SeatId { get; set; }
    public int RowNumber { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string SeatType { get; set; } = string.Empty;
    public decimal Price { get; set; }
}