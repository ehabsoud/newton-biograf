using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Services;

namespace NewtonsBiograf.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly BookingService _bookingService;

    public BookingsController(BookingService bookingService)
    {
        _bookingService = bookingService;
    }

    // Creates a new booking for the logged-in user
    [HttpPost]
    public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var booking = await _bookingService.CreateBookingAsync(dto, userId);

        if (booking == null)
        {
            return BadRequest("Invalid showtime or seat selection.");
        }

        return Ok(new
        {
            booking.Id,
            booking.BookingDate,
            booking.Status,
            booking.ShowtimeId,
            SeatIds = booking.BookingSeats.Select(bs => bs.SeatId),
            TotalPrice = booking.BookingSeats.Sum(bs => bs.Price)
        });
    }

    // Gets seat availability for a specific showtime
    [HttpGet("showtimes/{showtimeId}/seats")]
    public async Task<IActionResult> GetSeatAvailability(int showtimeId)
    {
        var seats = await _bookingService.GetSeatAvailabilityAsync(showtimeId);

        if (seats == null)
        {
            return NotFound("Showtime not found.");
        }

        return Ok(seats);
    }
}