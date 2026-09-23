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

        return Ok(new BookingConfirmationDto
        {
            Id = booking.Id,
            BookingDate = booking.BookingDate,
            Status = booking.Status,
            ShowtimeId = booking.ShowtimeId,
            Seats = booking.BookingSeats.Select(bs => new BookingSeatDto
            {
                SeatId = bs.SeatId,
                RowNumber = bs.Seat.RowNumber,
                SeatNumber = bs.Seat.SeatNumber,
                SeatType = bs.Seat.SeatType,
                Price = bs.Price
            }).ToList(),
            TotalPrice = booking.BookingSeats.Sum(bs => bs.Price)
        });
    }

    // Gets all bookings for the logged-in user
    [HttpGet]
    public async Task<IActionResult> GetCustomerBookings()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var bookings = await _bookingService.GetCustomerBookingsAsync(userId);

        return Ok(bookings);
    }

    // Gets detailed information for a booking owned by the logged-in user
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookingDetails(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var booking = await _bookingService.GetBookingDetailsAsync(id, userId);

        if (booking == null)
        {
            return NotFound("Booking not found.");
        }

        return Ok(booking);
    }

    // Cancels a booking owned by the logged-in user
    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var result = await _bookingService.CancelBookingAsync(id, userId);

        return result switch
        {
            CancelBookingResult.NotFound => NotFound("Booking not found."),
            CancelBookingResult.Forbidden => Forbid(),
            CancelBookingResult.AlreadyCancelled => Conflict("Booking is already cancelled."),
            CancelBookingResult.Success => Ok(),
            _ => BadRequest()
        };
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