using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Services;

public class MovieService : IMovieService
{
    private readonly ICinemaRepository<Movie> _repository;

    public MovieService(ICinemaRepository<Movie> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<MovieDto>> GetAllMoviesAsync()
    {
        var movies = await _repository.GetAllAsync();
        return movies.Select(ToDto);
    }

    public async Task<MovieDto?> GetMovieByIdAsync(int id)
    {
        var movie = await _repository.GetByIdAsync(id);
        return movie is null ? null : ToDto(movie);
    }

    public async Task<MovieDto> CreateMovieAsync(MovieDto dto)
    {
        var movie = new Movie(0, dto.Title, dto.Description, dto.ReleaseDate, dto.Genre, dto.DurationMinutes, dto.AgeRating);
        await _repository.AddAsync(movie);
        await _repository.SaveChangesAsync();
        return ToDto(movie);
    }

    public async Task<MovieDto?> UpdateMovieAsync(int id, MovieDto dto)
    {
        var movie = await _repository.GetByIdAsync(id);
        if (movie is null) return null;

        movie.Title = dto.Title;
        movie.Description = dto.Description;
        movie.ReleaseDate = dto.ReleaseDate;
        movie.Genre = dto.Genre;
        movie.DurationMinutes = dto.DurationMinutes;
        movie.AgeRating = dto.AgeRating;

        _repository.Update(movie);
        await _repository.SaveChangesAsync();
        return ToDto(movie);
    }

    public async Task<bool> DeleteMovieAsync(int id)
    {
        var movie = await _repository.GetByIdAsync(id);
        if (movie is null) return false;

        _repository.Delete(movie);
        return await _repository.SaveChangesAsync();
    }

    private static MovieDto ToDto(Movie movie) => new()
    {
        Id = movie.Id,
        Title = movie.Title,
        Description = movie.Description,
        DurationMinutes = movie.DurationMinutes,
        Genre = movie.Genre,
        ReleaseDate = movie.ReleaseDate,
        AgeRating = movie.AgeRating
    };
}