namespace NewtonsBiograf.API.DTOs
{
    // Contains the information needed when viewing a specific booking.
    public class BookingDetailsDto
    {
        public int Id { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ShowtimeId { get; set; }
        public DateTime ShowtimeStartTime { get; set; }
        public List<BookingSeatDto> Seats { get; set; } = new();
        public decimal TotalPrice { get; set; }
    }
}