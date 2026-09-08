using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Services;

// Handles the business logic for creating and managing showtimes,
// using the generic repository to talk to the database.
public class ShowtimeService : IShowtimeService
{
    private readonly ICinemaRepository<Showtime> _repository;
    
    public ShowtimeService(ICinemaRepository<Showtime> repository)
    {
        _repository = repository;
    }
    
    // Maps the incoming DTO to a Showtime entity, saves it,
    // and returns the created showtime (including its generated Id).
    public async Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeDto dto)
    {
        var showtime = new Showtime
        {
            MovieId = dto.MovieId,
            AuditoriumId = dto.AuditoriumId,
            StartTime = dto.StartTime,
            BasePrice = dto.BasePrice
        };

        await _repository.AddAsync(showtime);
        await _repository.SaveChangesAsync();

        return ToDto(showtime);
    }
    
    // Converts a Showtime entity into its corresponding DTO for API responses.
    private static ShowtimeDto ToDto(Showtime showtime) => new()
    {
        Id = showtime.Id,
        MovieId = showtime.MovieId,
        AuditoriumId = showtime.AuditoriumId,
        StartTime = showtime.StartTime,
        BasePrice = showtime.BasePrice
    };
}