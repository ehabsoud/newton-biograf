using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Services;

// Handles booking related business logic
public class BookingService
{
    private readonly ICinemaRepository<Booking> _bookingRepository;
    private readonly ICinemaRepository<Showtime> _showtimeRepository;
    private readonly ICinemaRepository<Seat> _seatRepository;

    public BookingService(
        ICinemaRepository<Booking> bookingRepository,
        ICinemaRepository<Showtime> showtimeRepository,
        ICinemaRepository<Seat> seatRepository)
    {
        _bookingRepository = bookingRepository;
        _showtimeRepository = showtimeRepository;
        _seatRepository = seatRepository;
    }

    // Creates a new booking for the logged-in user
    public async Task<Booking?> CreateBookingAsync(CreateBookingDto dto, string userId)
    {
        var showtime = await _showtimeRepository.GetByIdAsync(dto.ShowtimeId);

        if (showtime == null)
        {
            return null;
        }

        var booking = new Booking
        {
            UserId = userId,
            ShowtimeId = dto.ShowtimeId,
            BookingDate = DateTime.UtcNow,
            Status = "Confirmed"
        };

        foreach (var seatId in dto.SeatIds)
        {
            var seat = await _seatRepository.GetByIdAsync(seatId);

            if (seat == null)
            {
                return null;
            }

            booking.BookingSeats.Add(new BookingSeat
            {
                SeatId = seat.Id,
                Price = showtime.BasePrice
            });
        }

        await _bookingRepository.AddAsync(booking);
        await _bookingRepository.SaveChangesAsync();

        return booking;
    }
}