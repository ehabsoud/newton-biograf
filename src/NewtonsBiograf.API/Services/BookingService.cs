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
    private readonly ICinemaRepository<BookingSeat> _bookingSeatRepository;

    public BookingService(
        ICinemaRepository<Booking> bookingRepository,
        ICinemaRepository<Showtime> showtimeRepository,
        ICinemaRepository<Seat> seatRepository,
        ICinemaRepository<BookingSeat> bookingSeatRepository)
    {
        _bookingRepository = bookingRepository;
        _showtimeRepository = showtimeRepository;
        _seatRepository = seatRepository;
        _bookingSeatRepository = bookingSeatRepository;
    }

    // Creates a new booking for the logged-in user
    public async Task<Booking?> CreateBookingAsync(CreateBookingDto dto, string userId)
    {
        var showtime = await _showtimeRepository.GetByIdAsync(dto.ShowtimeId);

        if (showtime == null)
        {
            return null;
        }

        // NEW: Gets already booked seats for this showtime
        var bookings = await _bookingRepository.GetAllAsync();
        var bookingSeats = await _bookingSeatRepository.GetAllAsync();

        var activeBookingIds = bookings
            .Where(booking =>
                booking.ShowtimeId == dto.ShowtimeId &&
                booking.Status != "Cancelled")
            .Select(booking => booking.Id)
            .ToHashSet();

        var bookedSeatIds = bookingSeats
            .Where(bookingSeat => activeBookingIds.Contains(bookingSeat.BookingId))
            .Select(bookingSeat => bookingSeat.SeatId)
            .ToHashSet();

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

            // CHANGED: Validates auditorium and prevents double booking
            if (seat == null ||
                seat.AuditoriumId != showtime.AuditoriumId ||
                bookedSeatIds.Contains(seat.Id))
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

    // Gets seat availability for a specific showtime
    public async Task<IEnumerable<SeatAvailabilityDto>?> GetSeatAvailabilityAsync(int showtimeId)
    {
        var showtime = await _showtimeRepository.GetByIdAsync(showtimeId);

        if (showtime == null)
        {
            return null;
        }

        var seats = await _seatRepository.GetAllAsync();
        var bookings = await _bookingRepository.GetAllAsync();
        var bookingSeats = await _bookingSeatRepository.GetAllAsync();

        var auditoriumSeats = seats
            .Where(seat => seat.AuditoriumId == showtime.AuditoriumId);

        var activeBookingIds = bookings
            .Where(booking =>
                booking.ShowtimeId == showtimeId &&
                booking.Status != "Cancelled")
            .Select(booking => booking.Id)
            .ToHashSet();

        var bookedSeatIds = bookingSeats
            .Where(bookingSeat => activeBookingIds.Contains(bookingSeat.BookingId))
            .Select(bookingSeat => bookingSeat.SeatId)
            .ToHashSet();

        return auditoriumSeats.Select(seat => new SeatAvailabilityDto
        {
            Id = seat.Id,
            SeatNumber = seat.SeatNumber,
            SeatType = seat.SeatType,
            IsAvailable = !bookedSeatIds.Contains(seat.Id)
        });
    }
}