using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditoriumsController : ControllerBase
{
    private readonly ICinemaRepository<Auditorium> _repository;

    public AuditoriumsController(ICinemaRepository<Auditorium> repository)
    {
        _repository = repository;
    }

    // GET: api/auditoriums
    [HttpGet]
    public async Task<IActionResult> GetAuditoriums()
    {
        var auditoriums = await _repository.GetAllAsync();
        return Ok(auditoriums);
    }

    // GET: api/auditoriums/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAuditoriumById(int id)
    {
        var auditorium = await _repository.GetByIdAsync(id);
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
                SeatNumber = s.SeatNumber,
                Type = Enum.Parse<SeatType>(s.Type)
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
        var auditorium = await _repository.GetByIdAsync(id);
        if (auditorium == null) return NotFound();

        if (dto.Seats.Any(s => s.Type != "Standard" && s.Type != "VIP"))
        {
            return BadRequest(new { message = "Seat type must be Standard or VIP." });
        }

        auditorium.Name = dto.Name;
        auditorium.Capacity = dto.Capacity;
        auditorium.Seats = dto.Seats.Select(s => new Seat
        {
            RowNumber = s.RowNumber,
            SeatNumber = s.SeatNumber,
            Type = Enum.Parse<SeatType>(s.Type),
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

        _repository.Delete(auditorium);
        await _repository.SaveChangesAsync();

        return NoContent();
    }
}