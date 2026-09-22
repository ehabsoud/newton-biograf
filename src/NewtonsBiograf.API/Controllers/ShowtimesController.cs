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
    
    // Creates a new showtime. Restricted to Admin and Staff users,
    // matching the same access as deleting a showtime.
    [Authorize(Roles = "Admin,Staff")]
    [HttpPost]
    public async Task<IActionResult> CreateShowtime([FromBody] ShowtimeDto dto)
    {
        try
        {
            var created = await _showtimeService.CreateShowtimeAsync(dto);
            return CreatedAtAction(nameof(CreateShowtime), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            //Movie or Auditorium doesnt exist
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Overlapping showtime in the same auditorium.
            return Conflict( new  { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetShowtimes(
        [FromQuery] DateTime? date, 
        [FromQuery] int? auditoriumId, 
        [FromQuery] string? genre)
    {
        var showtimes = await _showtimeService.GetAllShowtimesAsync(date, auditoriumId, genre);
        return Ok(showtimes);
    }
    
    [Authorize(Roles = "Admin,Staff")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteShowtime(int id)
    {
        try
        {
            var deleted = await _showtimeService.DeleteShowtimeAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Updates an existing showtime. Restricted to Admin and Staff users,
    // matching the same access as creating and deleting a showtime.
    [Authorize(Roles = "Admin,Staff")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateShowtime(int id, [FromBody] ShowtimeDto dto)
    {
        try
        {
            var updated = await _showtimeService.UpdateShowtimeAsync(id, dto);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}