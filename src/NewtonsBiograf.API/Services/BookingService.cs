using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;
using Microsoft.EntityFrameworkCore;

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

        if (dto.SeatIds.Distinct().Count() != dto.SeatIds.Count)
        {
            return null;
        }

        // Gets already booked seats for this showtime
        var bookings = await _bookingRepository.FindAsync(booking =>
            booking.ShowtimeId == dto.ShowtimeId &&
            booking.Status != "Cancelled");

        var activeBookingIds = bookings
            .Select(booking => booking.Id)
            .ToHashSet();

        var bookingSeats = await _bookingSeatRepository.FindAsync(bookingSeat =>
            activeBookingIds.Contains(bookingSeat.BookingId));

        var bookedSeatIds = bookingSeats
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

            // Validates auditorium and prevents double booking
            if (seat == null ||
                seat.AuditoriumId != showtime.AuditoriumId ||
                bookedSeatIds.Contains(seat.Id))
            {
                return null;
            }

            booking.BookingSeats.Add(new BookingSeat
            {
                SeatId = seat.Id,
                Seat = seat,
                ShowtimeId = dto.ShowtimeId,
                IsActive = true,
                Price = showtime.BasePrice
            });
        }

        await _bookingRepository.AddAsync(booking);

        try
        {
            await _bookingRepository.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return null;
        }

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

        var auditoriumSeats = await _seatRepository.FindAsync(seat =>
        seat.AuditoriumId == showtime.AuditoriumId);

        var bookings = await _bookingRepository.FindAsync(booking =>
            booking.ShowtimeId == showtimeId &&
            booking.Status != "Cancelled");

        var activeBookingIds = bookings
            .Select(booking => booking.Id)
            .ToHashSet();

        var bookingSeats = await _bookingSeatRepository.FindAsync(bookingSeat =>
            activeBookingIds.Contains(bookingSeat.BookingId));

        var bookedSeatIds = bookingSeats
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