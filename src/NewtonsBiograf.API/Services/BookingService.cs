using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;
using Microsoft.EntityFrameworkCore;

namespace NewtonsBiograf.API.Services;

// Result of attempting to cancel a booking
public enum CancelBookingResult
{
    Success,
    NotFound,
    Forbidden,
    AlreadyCancelled
}

// Handles booking related business logic
public class BookingService
{
    private const string VipSeatType = "VIP";

    private readonly ICinemaRepository<Booking> _bookingRepository;
    private readonly ICinemaRepository<Showtime> _showtimeRepository;
    private readonly ICinemaRepository<Seat> _seatRepository;
    private readonly ICinemaRepository<BookingSeat> _bookingSeatRepository;
    private readonly IPricingService _pricingService;

    public BookingService(
        ICinemaRepository<Booking> bookingRepository,
        ICinemaRepository<Showtime> showtimeRepository,
        ICinemaRepository<Seat> seatRepository,
        ICinemaRepository<BookingSeat> bookingSeatRepository,
        IPricingService pricingService)
    {
        _bookingRepository = bookingRepository;
        _showtimeRepository = showtimeRepository;
        _seatRepository = seatRepository;
        _bookingSeatRepository = bookingSeatRepository;
        _pricingService = pricingService;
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

        var pricing = await _pricingService.GetVipSurchargeAsync();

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

            // VIP seats cost the showtime's base price plus the configured VIP surcharge
            var isVipSeat = string.Equals(seat.SeatType, VipSeatType, StringComparison.OrdinalIgnoreCase);
            var price = showtime.BasePrice + (isVipSeat ? pricing.VipSurcharge : 0);

            booking.BookingSeats.Add(new BookingSeat
            {
                SeatId = seat.Id,
                Seat = seat,
                ShowtimeId = dto.ShowtimeId,
                IsActive = true,
                Price = price
            });
        }

        await _bookingRepository.AddAsync(booking);

        // Acts as the final safety net against a race condition: two customers could pass
        // the earlier in-memory seat-availability check at nearly the same time, but the
        // database's unique constraint on booked seats will reject the second save.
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

    // Cancels a booking owned by the logged-in user, freeing up its seats
    public async Task<CancelBookingResult> CancelBookingAsync(int bookingId, string userId)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId);

        if (booking == null)
        {
            return CancelBookingResult.NotFound;
        }

        if (booking.UserId != userId)
        {
            return CancelBookingResult.Forbidden;
        }

        if (booking.Status == "Cancelled")
        {
            return CancelBookingResult.AlreadyCancelled;
        }

        booking.Status = "Cancelled";

        var bookingSeats = await _bookingSeatRepository.FindAsync(bookingSeat =>
            bookingSeat.BookingId == bookingId);

        foreach (var bookingSeat in bookingSeats)
        {
            bookingSeat.IsActive = false;
        }

        _bookingRepository.Update(booking);
        await _bookingRepository.SaveChangesAsync();

        return CancelBookingResult.Success;
    }

    // Gets seat availability for a specific showtime
    public async Task<IEnumerable<SeatAvailabilityDto>?> GetSeatAvailabilityAsync(int showtimeId)
    {
        var showtime = await _showtimeRepository.GetByIdAsync(showtimeId);

        if (showtime == null)
        {
            return null;
        }

        var pricing = await _pricingService.GetVipSurchargeAsync();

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
        return auditoriumSeats.Select(seat =>
        {
            var isVipSeat = string.Equals(seat.SeatType, VipSeatType, StringComparison.OrdinalIgnoreCase);
            var price = showtime.BasePrice + (isVipSeat ? pricing.VipSurcharge : 0);
            return new SeatAvailabilityDto
            {
                Id = seat.Id,
                RowNumber = seat.RowNumber,
                SeatNumber = seat.SeatNumber,
                SeatType = seat.SeatType,
                IsAvailable = !bookedSeatIds.Contains(seat.Id),
                Price = price
            };
        });
    }

    // Gets all bookings for the logged-in user
    public async Task<IEnumerable<CustomerBookingDto>> GetCustomerBookingsAsync(string userId)
    {
        var bookings = await _bookingRepository.FindAsync(booking =>
            booking.UserId == userId);

        return bookings.Select(booking => new CustomerBookingDto
        {
            Id = booking.Id,
            BookingDate = booking.BookingDate,
            Status = booking.Status,
            ShowtimeId = booking.ShowtimeId
        });
    }

    // Gets detailed information for a booking owned by the logged-in user
    public async Task<BookingDetailsDto?> GetBookingDetailsAsync(int bookingId, string userId)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId);

        if (booking == null || booking.UserId != userId)
        {
            return null;
        }

        var showtime = await _showtimeRepository.GetByIdAsync(booking.ShowtimeId);

        if (showtime == null)
        {
            return null;
        }

        var bookingSeats = await _bookingSeatRepository.FindAsync(bookingSeat =>
            bookingSeat.BookingId == bookingId);

        var seats = new List<BookingSeatDto>();

        foreach (var bookingSeat in bookingSeats)
        {
            var seat = await _seatRepository.GetByIdAsync(bookingSeat.SeatId);

            if (seat != null)
            {
                seats.Add(new BookingSeatDto
                {
                    SeatId = seat.Id,
                    RowNumber = seat.RowNumber,
                    SeatNumber = seat.SeatNumber,
                    SeatType = seat.SeatType,
                    Price = bookingSeat.Price
                });
            }
        }

        return new BookingDetailsDto
        {
            Id = booking.Id,
            BookingDate = booking.BookingDate,
            Status = booking.Status,
            ShowtimeId = booking.ShowtimeId,
            ShowtimeStartTime = showtime.StartTime,
            Seats = seats,
            TotalPrice = bookingSeats.Sum(bookingSeat => bookingSeat.Price)
        };
    }
}