using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Services;
namespace NewtonsBiograf.API.Controllers;

// Exposes endpoints for managing showtimes.
[ApiController]
[Route("api/[controller]")]
public class ShowtimesController : ControllerBase
{
    private readonly IShowtimeService _showtimeService;
    
    public ShowtimesController(IShowtimeService showtimeService)
    {
        _showtimeService = showtimeService;
    }
    
    // Creates a new showtime. Restricted to Admin users only,
    // since only admins should be able to schedule showtimes.
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateShowtime([FromBody] ShowtimeDto dto)
    {
        var created = await _showtimeService.CreateShowtimeAsync(dto);
        return CreatedAtAction(nameof(CreateShowtime), new { id = created.Id }, created);
    }
}