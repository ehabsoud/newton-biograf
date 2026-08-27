using NewtonsBiograf.API.DTOs;


namespace NewtonsBiograf.API.Services;

public interface IMovieService
{
    Task<IEnumerable<MovieDto>> GetAllMoviesAsync();
    Task<MovieDto?> GetMovieByIdAsync(int id);
    Task<MovieDto> CreateMovieAsync(MovieDto movieDto);
    Task<MovieDto?> UpdateMovieAsync(int id, MovieDto movieDto);
    Task<bool> DeleteMovieAsync(int id);
}