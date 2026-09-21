using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonsBiograf.API.Data;
using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditoriumsController : ControllerBase
{
    private readonly ICinemaRepository<Auditorium> _repository;
    private readonly CinemaDbContext _context;

    public AuditoriumsController(ICinemaRepository<Auditorium> repository, CinemaDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    // GET: api/auditoriums
    [HttpGet]
    public async Task<IActionResult> GetAuditoriums()
    {
        var auditoriums = await _context.Auditoriums
            .Include(a => a.Seats)
            .ToListAsync();
        return Ok(auditoriums);
    }

    // GET: api/auditoriums/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAuditoriumById(int id)
    {
        var auditorium = await _context.Auditoriums
            .Include(a => a.Seats)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (auditorium == null) return NotFound();
        return Ok(auditorium);
    }

    // POST: api/auditoriums
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateAuditorium([FromBody] AuditoriumDto dto)
    {
        if (dto.Seats.Any(s => s.Type != "Standard" && s.Type != "VIP"))
        {
            return BadRequest(new { message = "Seat type must be Standard or VIP." });
        }

        var auditorium = new Auditorium
        {
            Name = dto.Name,
            Capacity = dto.Capacity,
            Seats = dto.Seats.Select(s => new Seat
            {
                RowNumber = s.RowNumber,
                SeatNumber = s.SeatNumber.ToString(),
                SeatType = s.Type,
            }).ToList()
        };

        await _repository.AddAsync(auditorium);
        await _repository.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAuditoriumById), new { id = auditorium.Id }, auditorium);
    }

    // PUT: api/auditoriums/{id}
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAuditorium(int id, [FromBody] AuditoriumDto dto)
    {
        var auditorium = await _context.Auditoriums
            .Include(a => a.Seats)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (auditorium == null) return NotFound();

        if (dto.Seats.Any(s => s.Type != "Standard" && s.Type != "VIP"))
        {
            return BadRequest(new { message = "Seat type must be Standard or VIP." });
        }

        auditorium.Name = dto.Name;
        auditorium.Capacity = dto.Capacity;

        _context.Seats.RemoveRange(auditorium.Seats);

        auditorium.Seats = dto.Seats.Select(s => new Seat
        {
            RowNumber = s.RowNumber,
            SeatNumber = s.SeatNumber.ToString(),
            SeatType= s.Type,
            AuditoriumId = auditorium.Id
        }).ToList();

        _repository.Update(auditorium);
        await _repository.SaveChangesAsync();

        return Ok(auditorium);
    }

    // DELETE: api/auditoriums/{id}
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAuditorium(int id)
    {
        var auditorium = await _repository.GetByIdAsync(id);
        if (auditorium == null) return NotFound();

        // Block deletion if any showtime (with or without bookings) is linked to this auditorium,
        // so showtimes and their bookings are never removed implicitly.
        var hasShowtimes = await _context.Showtimes.AnyAsync(s => s.AuditoriumId == id);
        if (hasShowtimes)
        {
            return Conflict(new
            {
                message = "Cannot delete an auditorium that has showtimes. Remove or move its showtimes first."
            });
        }
        
        _repository.Delete(auditorium);
        await _repository.SaveChangesAsync();

        return NoContent();
    }
}