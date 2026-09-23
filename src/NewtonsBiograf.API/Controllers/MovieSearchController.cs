using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonsBiograf.API.Services;

namespace NewtonsBiograf.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovieSearchController : ControllerBase
{
    private readonly ITmdbService _tmdbService;

    public MovieSearchController(ITmdbService tmdbService)
    {
        _tmdbService = tmdbService;
    }

    // Admin-only, since this is meant to help pre-fill the "create movie" form,
    // not a public feature.
    [Authorize(Roles = "Admin,Staff")]
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return BadRequest(new { message = "Title is required." });
        }

        try
        {
            var results = await _tmdbService.SearchMoviesAsync(title);
            return Ok(results);
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, new { message = "Could not reach the movie database. Try again later." });
        }
    }
}