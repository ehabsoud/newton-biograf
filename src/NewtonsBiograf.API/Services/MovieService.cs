using System.Linq.Expressions;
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

    public async Task<IEnumerable<MovieDto>> GetAllMoviesAsync(string? genre = null, int? ageRating = null)
    {
        // Null filters are skipped, so this covers "no filter", "genre only",
        // "age rating only" and "both" with a single query built by LINQ and
        // translated to SQL - the database does the filtering, not this code.
        Expression<Func<Movie, bool>> predicate = movie =>
            (string.IsNullOrEmpty(genre) || movie.Genre.ToLower() == genre.ToLower()) &&
            (!ageRating.HasValue || movie.AgeRating == ageRating.Value);

        var movies = await _repository.FindAsync(predicate);
        return movies.Select(ToDto);
    }

    public async Task<MovieDto?> GetMovieByIdAsync(int id)
    {
        var movie = await _repository.GetByIdAsync(id);
        return movie is null ? null : ToDto(movie);
    }

    public async Task<MovieDto> CreateMovieAsync(MovieDto dto)
    {
        // Prevent duplicate movies regardless of title casing.
        var existingMovies = await _repository.FindAsync(movie =>
            movie.Title.ToLower() == dto.Title.ToLower());

        if (existingMovies.Any())
        {
            throw new InvalidOperationException(
                $"A movie with the title '{dto.Title}' already exists.");
        }

        var movie = new Movie(
            0,
            dto.Title,
            dto.Description,
            dto.Genre,
            dto.DurationMinutes,
            dto.AgeRating,
            dto.PosterUrl);

        await _repository.AddAsync(movie);
        await _repository.SaveChangesAsync();

        return ToDto(movie);
    }

    public async Task<MovieDto?> UpdateMovieAsync(int id, MovieDto dto)
    {
        var movie = await _repository.GetByIdAsync(id);
        if (movie is null) return null;

        // Prevent renaming a movie to a title already used by another movie.
        var existingMovies = await _repository.FindAsync(existingMovie =>
            existingMovie.Id != id &&
            existingMovie.Title.ToLower() == dto.Title.ToLower());

        if (existingMovies.Any())
        {
            throw new InvalidOperationException(
                $"A movie with the title '{dto.Title}' already exists.");
        }

        movie.Title = dto.Title;
        movie.Description = dto.Description;
        movie.Genre = dto.Genre;
        movie.DurationMinutes = dto.DurationMinutes;
        movie.AgeRating = dto.AgeRating;
        movie.PosterUrl = dto.PosterUrl;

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
        AgeRating = movie.AgeRating,
        PosterUrl = movie.PosterUrl
    };
}