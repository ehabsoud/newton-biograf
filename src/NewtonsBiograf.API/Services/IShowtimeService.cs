using NewtonsBiograf.API.DTOs;

namespace NewtonsBiograf.API.Services;

// Defines the business logic operations available for showtimes.
public interface IShowtimeService
{
    // Creates a new showtime and persists it to the database.
    Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeDto dto);
    
    // Optional filters: date matches the whole day (time ignored), auditoriumId and genre
    // Any combination of null filters means "no restriction" for that field.
    Task<IEnumerable<ShowtimeDto>> GetAllShowtimesAsync(
        DateTime? date = null,
        int? auditoriumId = null,
        string? genre = null);
    Task<bool> DeleteShowtimeAsync(int id);
    Task<ShowtimeDto?> UpdateShowtimeAsync(int id, ShowtimeDto dto);
    
    
}