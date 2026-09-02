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
}