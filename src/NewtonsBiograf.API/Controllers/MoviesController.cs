using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Services;

namespace NewtonsBiograf.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;

    public MoviesController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    // GET /api/Movies?genre=Action&ageRating=15 - both parameters are optional and combinable.
    [HttpGet]
    public async Task<IActionResult> GetMovies([FromQuery] string? genre, [FromQuery] int? ageRating)
    {
        var movies = await _movieService.GetAllMoviesAsync(genre, ageRating);
        return Ok(movies);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMovieById(int id)
    {
        var movie = await _movieService.GetMovieByIdAsync(id);
        if (movie == null) return NotFound();
        return Ok(movie);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateMovie([FromBody] MovieDto dto)
    {
        try
        {
            var created = await _movieService.CreateMovieAsync(dto);

            return CreatedAtAction(
                nameof(GetMovieById),
                new { id = created.Id },
                created);
        }
        catch (InvalidOperationException ex)
        {
            // Business rule violations are returned as conflicts to the client.
            return Conflict(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMovie(int id, [FromBody] MovieDto dto)
    {
        try
        {
            var updated = await _movieService.UpdateMovieAsync(id, dto);

            if (updated == null) return NotFound();

            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            // Business rule violations are returned as conflicts to the client.
            return Conflict(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var deleted = await _movieService.DeleteMovieAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}