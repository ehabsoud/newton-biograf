using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Services;

// Handles the business logic for creating and managing showtimes,
// using the generic repository to talk to the database.
public class ShowtimeService : IShowtimeService
{
    private readonly ICinemaRepository<Showtime> _repository;
    private readonly ICinemaRepository<Movie> _movieRepository;
    private readonly ICinemaRepository<Auditorium> _auditoriumRepository;
    private readonly ICinemaRepository<Booking> _bookingRepository;
    
    public ShowtimeService(
        ICinemaRepository<Showtime> repository, 
        ICinemaRepository<Movie> movieRepository,
        ICinemaRepository<Auditorium> auditoriumRepository,
        ICinemaRepository<Booking> bookingRepository)
    {
        _repository = repository;
        _movieRepository = movieRepository;
        _auditoriumRepository = auditoriumRepository;
        _bookingRepository = bookingRepository;
    }
    
    public async Task<ShowtimeDto> CreateShowtimeAsync(ShowtimeDto dto)
    {
        var movie = await _movieRepository.GetByIdAsync(dto.MovieId);
        if (movie == null)
            throw new ArgumentException($"Movie with id {dto.MovieId} does not exist");
        
        var auditorium = await _auditoriumRepository.GetByIdAsync(dto.AuditoriumId);
        if(auditorium == null) 
            throw new ArgumentException($"Auditorium with id {dto.AuditoriumId} does not exist");

        var newStart = dto.StartTime;
        var newEnd = dto.StartTime.AddMinutes(movie.DurationMinutes);
        
        // Load existing showtimes with their movies to check for overlaps in the same auditorium. 
        // Reuses the generic repository's Include aware overload
        var showtimesInAuditorium = (await _repository.GetAllAsync(s => s.Movie))
            .Where(s => s.AuditoriumId == dto.AuditoriumId);

        foreach (var existing in showtimesInAuditorium)
        {
            var existingStart = existing.StartTime;
            var existingEnd = existing.StartTime.AddMinutes(existing.Movie.DurationMinutes);
            
            // Two time intervals overlap if and only if each one starts before the other ends.
            bool overlaps = newStart < existingEnd && existingStart < newEnd;
            if (overlaps) 
                throw new InvalidOperationException($"This showtime overlaps with an existing showtime in auditorium {dto.AuditoriumId}");        }
        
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
    
    public async Task<bool> DeleteShowtimeAsync(int id)
    {
        var showtime = await _repository.GetByIdAsync(id);
        if (showtime == null)
            return false;

        var activeBookings = await _bookingRepository.FindAsync(b => b.ShowtimeId == id && b.Status != "Cancelled");
        if (activeBookings.Any())
            throw new InvalidOperationException("Cannot delete a showtime that has active bookings.");

        _repository.Delete(showtime);
        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<ShowtimeDto?> UpdateShowtimeAsync(int id, ShowtimeDto dto)
    {
        var showtime = await _repository.GetByIdAsync(id);
        if (showtime == null)
            return null;

        var movie = await _movieRepository.GetByIdAsync(dto.MovieId);
        if (movie == null)
            throw new ArgumentException($"Movie with id {dto.MovieId} does not exist");

        var auditorium = await _auditoriumRepository.GetByIdAsync(dto.AuditoriumId);
        if (auditorium == null)
            throw new ArgumentException($"Auditorium with id {dto.AuditoriumId} does not exist");

        var newStart = dto.StartTime;
        var newEnd = dto.StartTime.AddMinutes(movie.DurationMinutes);

        // Exclude the showtime itself from the overlap check, otherwise it would always conflict with its own current time.
        var showtimesInAuditorium = (await _repository.GetAllAsync(s => s.Movie))
            .Where(s => s.AuditoriumId == dto.AuditoriumId && s.Id != id);

        foreach (var existing in showtimesInAuditorium)
        {
            var existingStart = existing.StartTime;
            var existingEnd = existing.StartTime.AddMinutes(existing.Movie.DurationMinutes);

            // Two time intervals overlap if and only if each one starts before the other ends.
            bool overlaps = newStart < existingEnd && existingStart < newEnd;
            if (overlaps)
                throw new InvalidOperationException($"This showtime overlaps with an existing showtime in auditorium {dto.AuditoriumId}");
        }

        showtime.MovieId = dto.MovieId;
        showtime.AuditoriumId = dto.AuditoriumId;
        showtime.StartTime = dto.StartTime;
        showtime.BasePrice = dto.BasePrice;

        _repository.Update(showtime);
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
    
    // Uses the generic repository's Include-aware overload to eagerly load
    // the related Movie and Auditorium data, then filters in memory with LINQ.
    // Genre requires a join against Movie since it isn't a field on Showtime itself.
    public async Task<IEnumerable<ShowtimeDto>> GetAllShowtimesAsync(
        DateTime? date = null,
        int? auditoriumId = null,
        string? genre = null)
    {
        var showtimes = await _repository.GetAllAsync(s => s.Movie, s => s.Auditorium);
        
        var filtered = showtimes.AsEnumerable();
        if (date.HasValue)
            filtered = filtered.Where(s => s.StartTime.Date == date.Value.Date);
        
        if (auditoriumId.HasValue)
            filtered = filtered.Where(s => s.AuditoriumId == auditoriumId.Value);
        
        if (!string.IsNullOrWhiteSpace(genre))
            filtered = filtered.Where(s => s.Movie.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));
            
        return filtered.Select(s => new ShowtimeDto
        {
            Id = s.Id,
            MovieId = s.MovieId,
            AuditoriumId = s.AuditoriumId,
            StartTime = s.StartTime,
            BasePrice = s.BasePrice,
            MovieTitle = s.Movie.Title,
            AuditoriumName = s.Auditorium.Name
        });
    }
}