using Moq;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;
using NewtonsBiograf.API.Services;
using static NewtonsBiograf.Tests.TestHelpers;

namespace NewtonsBiograf.Tests;

public class BookingServiceTests
{
    private const string UserId = "user-1";

    // Builds a BookingService backed by in-memory repositories seeded with one showtime
    // (base price 100) in auditorium 1, three standard/VIP seats in that auditorium, and
    // one standard seat in a different auditorium. Existing bookings/pricing can be seeded
    // via the optional parameters.
    private static (BookingService Service, List<Booking> Bookings, List<BookingSeat> BookingSeats) CreateService(
        decimal vipSurcharge = 50m,
        List<Booking>? existingBookings = null,
        List<BookingSeat>? existingBookingSeats = null)
    {
        var showtimes = new List<Showtime>
        {
            new() { Id = 1, MovieId = 1, AuditoriumId = 1, StartTime = DateTime.UtcNow.AddDays(1), BasePrice = 100m }
        };

        var seats = new List<Seat>
        {
           new() { Id = 1, SeatNumber = "A1", SeatType = "Standard", AuditoriumId = 1 },
           new() { Id = 2, SeatNumber = "A2", SeatType = "VIP", AuditoriumId = 1 },
           new() { Id = 3, SeatNumber = "A3", SeatType = "Standard", AuditoriumId = 1 },
           new() { Id = 4, SeatNumber = "B1", SeatType = "Standard", AuditoriumId = 2 }
        };

        var bookings = existingBookings ?? new List<Booking>();
        var bookingSeats = existingBookingSeats ?? new List<BookingSeat>();

        var showtimeRepo = CreateRepositoryMock(showtimes, s => s.Id);
        var seatRepo = CreateRepositoryMock(seats, s => s.Id);
        var bookingRepo = CreateRepositoryMock(bookings, b => b.Id);
        var bookingSeatRepo = CreateRepositoryMock(bookingSeats, bs => bs.Id);

        // A real DbContext cascade-saves a booking's nested BookingSeats along with the booking
        // itself, so subsequent FindAsync calls against the BookingSeat repository see them too.
        // Mirror that here so back-to-back CreateBookingAsync calls correctly see previously booked seats.
        bookingRepo.Setup(r => r.AddAsync(It.IsAny<Booking>()))
            .Callback<Booking>(booking =>
            {
                bookings.Add(booking);
                bookingSeats.AddRange(booking.BookingSeats);
            })
            .Returns(Task.CompletedTask);

        var pricingServiceMock = new Mock<IPricingService>();
        pricingServiceMock.Setup(p => p.GetVipSurchargeAsync())
            .ReturnsAsync(new PricingSettingsDto { VipSurcharge = vipSurcharge });

        var service = new BookingService(
            bookingRepo.Object,
            showtimeRepo.Object,
            seatRepo.Object,
            bookingSeatRepo.Object,
            pricingServiceMock.Object);

        return (service, bookings, bookingSeats);
    }

    [Fact]
    public async Task CreateBookingAsync_WithSingleStandardSeat_SavesBookingWithBasePrice()
    {
        var (service, bookings, _) = CreateService();
        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1 } };

        var result = await service.CreateBookingAsync(dto, UserId);

        Assert.NotNull(result);
        Assert.Equal(UserId, result!.UserId);
        Assert.Equal(1, result.ShowtimeId);
        Assert.Equal("Confirmed", result.Status);
        Assert.Single(result.BookingSeats);
        Assert.Equal(100m, result.BookingSeats.Single().Price);
        Assert.Contains(result, bookings);
    }

    [Fact]
    public async Task CreateBookingAsync_WithMultipleStandardSeats_SavesAllBookingSeatsCorrectly()
    {
        var (service, _, _) = CreateService();
        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1, 3 } };

        var result = await service.CreateBookingAsync(dto, UserId);

        Assert.NotNull(result);
        Assert.Equal(2, result!.BookingSeats.Count);
        Assert.Equal(new[] { 1, 3 }, result.BookingSeats.Select(bs => bs.SeatId).OrderBy(id => id));
        Assert.All(result.BookingSeats, bs =>
        {
            Assert.Equal(1, bs.ShowtimeId);
            Assert.True(bs.IsActive);
            Assert.Equal(100m, bs.Price);
        });
    }

    [Fact]
    public async Task CreateBookingAsync_WithVipSeat_AppliesVipSurchargeToSeatPrice()
    {
        var (service, _, _) = CreateService(vipSurcharge: 75m);
        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 2 } };

        var result = await service.CreateBookingAsync(dto, UserId);

        Assert.NotNull(result);
        var bookedSeat = result!.BookingSeats.Single();
        Assert.Equal(2, bookedSeat.SeatId);
        Assert.Equal(175m, bookedSeat.Price); // 100 base price + 75 VIP surcharge
    }

    [Fact]
    public async Task CreateBookingAsync_WithMixOfStandardAndVipSeats_CalculatesTotalPriceCorrectly()
    {
        var (service, _, _) = CreateService(vipSurcharge: 50m);
        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1, 2 } };

        var result = await service.CreateBookingAsync(dto, UserId);

        Assert.NotNull(result);
        var standardSeat = result!.BookingSeats.Single(bs => bs.SeatId == 1);
        var vipSeat = result.BookingSeats.Single(bs => bs.SeatId == 2);
        Assert.Equal(100m, standardSeat.Price);
        Assert.Equal(150m, vipSeat.Price);

        var totalPrice = result.BookingSeats.Sum(bs => bs.Price);
        Assert.Equal(250m, totalPrice);
    }

    [Fact]
    public async Task CreateBookingAsync_WithNonExistentShowtime_ReturnsNull()
    {
        var (service, bookings, _) = CreateService();
        var dto = new CreateBookingDto { ShowtimeId = 99, SeatIds = new List<int> { 1 } };

        var result = await service.CreateBookingAsync(dto, UserId);

        Assert.Null(result);
        Assert.Empty(bookings);
    }

    [Fact]
    public async Task CreateBookingAsync_WithDuplicateSeatIdsInRequest_ReturnsNull()
    {
        var (service, bookings, _) = CreateService();
        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1, 1 } };

        var result = await service.CreateBookingAsync(dto, UserId);

        Assert.Null(result);
        Assert.Empty(bookings);
    }

    [Fact]
    public async Task CreateBookingAsync_WithNonExistentSeatId_ReturnsNull()
    {
        var (service, bookings, _) = CreateService();
        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 999 } };

        var result = await service.CreateBookingAsync(dto, UserId);

        Assert.Null(result);
        Assert.Empty(bookings);
    }

    [Fact]
    public async Task CreateBookingAsync_WithSeatFromDifferentAuditorium_ReturnsNull()
    {
        var (service, bookings, _) = CreateService();
        // Seat 4 belongs to auditorium 2, but the showtime plays in auditorium 1
        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 4 } };

        var result = await service.CreateBookingAsync(dto, UserId);

        Assert.Null(result);
        Assert.Empty(bookings);
    }

    [Fact]
    public async Task CreateBookingAsync_WithAlreadyBookedSeat_ReturnsNull()
    {
        var existingBooking = new Booking { Id = 1, UserId = "other-user", ShowtimeId = 1, Status = "Confirmed" };
        var existingBookingSeats = new List<BookingSeat>
        {
            new() { Id = 1, BookingId = 1, SeatId = 1, ShowtimeId = 1, IsActive = true, Price = 100m }
        };
        var (service, bookings, _) = CreateService(
            existingBookings: new List<Booking> { existingBooking },
            existingBookingSeats: existingBookingSeats);

        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1 } };

        var result = await service.CreateBookingAsync(dto, UserId);

        Assert.Null(result);
        Assert.Single(bookings); // Only the pre-existing booking remains, nothing new was saved
    }

    [Fact]
    public async Task CreateBookingAsync_WithSeatFromCancelledBooking_AllowsRebooking()
    {
        var cancelledBooking = new Booking { Id = 1, UserId = "other-user", ShowtimeId = 1, Status = "Cancelled" };
        var existingBookingSeats = new List<BookingSeat>
        {
            new() { Id = 1, BookingId = 1, SeatId = 1, ShowtimeId = 1, IsActive = false, Price = 100m }
        };
        var (service, _, _) = CreateService(
            existingBookings: new List<Booking> { cancelledBooking },
            existingBookingSeats: existingBookingSeats);

        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1 } };

        var result = await service.CreateBookingAsync(dto, UserId);

        Assert.NotNull(result);
        Assert.Equal(1, result!.BookingSeats.Single().SeatId);
    }

    [Fact]
    public async Task CancelBookingAsync_ByOwner_CancelsBookingAndDeactivatesSeats()
    {
        var booking = new Booking { Id = 1, UserId = UserId, ShowtimeId = 1, Status = "Confirmed" };
        var bookingSeats = new List<BookingSeat>
        {
            new() { Id = 1, BookingId = 1, SeatId = 1, ShowtimeId = 1, IsActive = true, Price = 100m },
            new() { Id = 2, BookingId = 1, SeatId = 2, ShowtimeId = 1, IsActive = true, Price = 150m }
        };
        var (service, bookings, _) = CreateService(
            existingBookings: new List<Booking> { booking },
            existingBookingSeats: bookingSeats);

        var result = await service.CancelBookingAsync(1, UserId);

        Assert.Equal(CancelBookingResult.Success, result);
        Assert.Equal("Cancelled", bookings.Single().Status);
        Assert.All(bookingSeats, bs => Assert.False(bs.IsActive));
    }

    [Fact]
    public async Task CancelBookingAsync_MakesSeatAvailableForNewBookingByAnotherUser()
    {
        var booking = new Booking { Id = 1, UserId = UserId, ShowtimeId = 1, Status = "Confirmed" };
        var bookingSeats = new List<BookingSeat>
        {
            new() { Id = 1, BookingId = 1, SeatId = 1, ShowtimeId = 1, IsActive = true, Price = 100m }
        };
        var (service, _, _) = CreateService(
            existingBookings: new List<Booking> { booking },
            existingBookingSeats: bookingSeats);

        await service.CancelBookingAsync(1, UserId);

        var availability = await service.GetSeatAvailabilityAsync(1);
        Assert.True(availability!.Single(s => s.Id == 1).IsAvailable);

        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1 } };
        var newBooking = await service.CreateBookingAsync(dto, "other-user");

        Assert.NotNull(newBooking);
        Assert.Equal(1, newBooking!.BookingSeats.Single().SeatId);
    }

    [Fact]
    public async Task CancelBookingAsync_ByNonOwner_ReturnsForbiddenAndLeavesBookingUnchanged()
    {
        // The requesting user (UserId) does not own this booking, which belongs to "other-user"
        var booking = new Booking { Id = 1, UserId = "other-user", ShowtimeId = 1, Status = "Confirmed" };
        var bookingSeats = new List<BookingSeat>
        {
            new() { Id = 1, BookingId = 1, SeatId = 1, ShowtimeId = 1, IsActive = true, Price = 100m }
        };
        var (service, bookings, _) = CreateService(
            existingBookings: new List<Booking> { booking },
            existingBookingSeats: bookingSeats);

        var result = await service.CancelBookingAsync(1, UserId);

        Assert.Equal(CancelBookingResult.Forbidden, result);
        Assert.Equal("Confirmed", bookings.Single().Status);
        Assert.True(bookingSeats.Single().IsActive);
    }

    [Fact]
    public async Task CancelBookingAsync_WithNonExistentBooking_ReturnsNotFound()
    {
        var (service, _, _) = CreateService();

        var result = await service.CancelBookingAsync(99, UserId);

        Assert.Equal(CancelBookingResult.NotFound, result);
    }

    [Fact]
    public async Task CancelBookingAsync_WhenAlreadyCancelled_ReturnsAlreadyCancelled()
    {
        var booking = new Booking { Id = 1, UserId = UserId, ShowtimeId = 1, Status = "Cancelled" };
        var (service, _, _) = CreateService(existingBookings: new List<Booking> { booking });

        var result = await service.CancelBookingAsync(1, UserId);

        Assert.Equal(CancelBookingResult.AlreadyCancelled, result);
    }

    [Fact]
    public async Task GetCustomerBookingsAsync_AfterCancellation_ReflectsCancelledStatusInHistory()
    {
        var booking = new Booking { Id = 1, UserId = UserId, ShowtimeId = 1, Status = "Confirmed" };
        var (service, _, _) = CreateService(existingBookings: new List<Booking> { booking });

        await service.CancelBookingAsync(1, UserId);
        var history = await service.GetCustomerBookingsAsync(UserId);

        Assert.Equal("Cancelled", history.Single(b => b.Id == 1).Status);
    }

[Fact]
public async Task GetCustomerBookingsAsync_ReturnsOnlyBookingsForCurrentUser()
{
    var bookings = new List<Booking>
    {
        new() { Id = 1, UserId = UserId, ShowtimeId = 1, Status = "Confirmed" },
        new() { Id = 2, UserId = "other-user", ShowtimeId = 1, Status = "Confirmed" }
    };

    var (service, _, _) = CreateService(existingBookings: bookings);

    var result = await service.GetCustomerBookingsAsync(UserId);

    Assert.Single(result);
    Assert.Equal(1, result.Single().Id);
}

[Fact]
public async Task GetCustomerBookingsAsync_WithNoBookings_ReturnsEmptyList()
{
    var (service, _, _) = CreateService();

    var result = await service.GetCustomerBookingsAsync(UserId);

    Assert.Empty(result);
}

[Fact]
public async Task GetCustomerBookingsAsync_ReturnsBookingStatus()
{
    var bookings = new List<Booking>
    {
        new() { Id = 1, UserId = UserId, ShowtimeId = 1, Status = "Confirmed" }
    };

    var (service, _, _) = CreateService(existingBookings: bookings);

    var result = await service.GetCustomerBookingsAsync(UserId);

    Assert.Single(result);
    Assert.Equal("Confirmed", result.Single().Status);
}

[Fact]
public async Task GetBookingDetailsAsync_WithValidBooking_ReturnsSeatsTimeAndStatus()
{
    var booking = new Booking
    {
        Id = 1,
        UserId = UserId,
        ShowtimeId = 1,
        BookingDate = DateTime.UtcNow,
        Status = "Confirmed"
    };

    var bookingSeats = new List<BookingSeat>
    {
        new()
        {
            Id = 1,
            BookingId = 1,
            SeatId = 1,
            ShowtimeId = 1,
            IsActive = true,
            Price = 100m
        },
        new()
        {
            Id = 2,
            BookingId = 1,
            SeatId = 2,
            ShowtimeId = 1,
            IsActive = true,
            Price = 150m
        }
    };

    var (service, _, _) = CreateService(
        existingBookings: new List<Booking> { booking },
        existingBookingSeats: bookingSeats);

    var result = await service.GetBookingDetailsAsync(1, UserId);

    Assert.NotNull(result);
    Assert.Equal("Confirmed", result!.Status);
    Assert.Equal(1, result.ShowtimeId);
    Assert.NotEqual(default, result.ShowtimeStartTime);
    Assert.Equal(2, result.Seats.Count);
    Assert.Contains(result.Seats, seat =>
        seat.SeatNumber == "A1" && seat.SeatType == "Standard");
    Assert.Contains(result.Seats, seat =>
        seat.SeatNumber == "A2" && seat.SeatType == "VIP");
    Assert.Equal(250m, result.TotalPrice);
}

[Fact]
public async Task GetBookingDetailsAsync_WithNonExistentBooking_ReturnsNull()
{
    var (service, _, _) = CreateService();

    var result = await service.GetBookingDetailsAsync(99, UserId);

    Assert.Null(result);
}

[Fact]
public async Task GetBookingDetailsAsync_WhenBookingBelongsToAnotherUser_ReturnsNull()
{
    var booking = new Booking
    {
        Id = 1,
        UserId = "other-user",
        ShowtimeId = 1,
        Status = "Confirmed"
    };

    var (service, _, _) = CreateService(
        existingBookings: new List<Booking> { booking });

    var result = await service.GetBookingDetailsAsync(1, UserId);

    Assert.Null(result);
}
}
