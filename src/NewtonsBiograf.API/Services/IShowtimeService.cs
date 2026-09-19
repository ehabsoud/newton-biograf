using NewtonsBiograf.API.DTOs;

namespace NewtonsBiograf.API.Services;

// Defines the business logic operations available for showtimes.
public interface IShowtimeService
{
    // Creates a new showtime and persists it to the database.
    Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeDto dto);
    Task<IEnumerable<ShowtimeDto>> GetAllShowtimesAsync();
    Task<bool> DeleteShowtimeAsync(int id);
    Task<ShowtimeDto?> UpdateShowtimeAsync(int id, ShowtimeDto dto);
}