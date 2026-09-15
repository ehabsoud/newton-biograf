namespace NewtonsBiograf.API.DTOs;

public class BookingConfirmationDto
{
    public int Id { get; set; }
    public DateTime BookingDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int ShowtimeId { get; set; }
    public List<BookingSeatDto> Seats { get; set; } = new();
    public decimal TotalPrice { get; set; }
}