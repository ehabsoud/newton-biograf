using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NewtonsBiograf.API.Controllers;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;
using NewtonsBiograf.API.Services;
using static NewtonsBiograf.Tests.TestHelpers;

namespace NewtonsBiograf.Tests;

public class BookingsControllerTests
{
    private const string UserId = "user-1";

    private static BookingsController CreateController(decimal vipSurcharge = 50m, string? userId = UserId)
    {
        var showtimes = new List<Showtime>
        {
            new() { Id = 1, MovieId = 1, AuditoriumId = 1, StartTime = DateTime.UtcNow.AddDays(1), BasePrice = 100m }
        };

        var seats = new List<Seat>
        {
            new() { Id = 1, SeatNumber = "A1", SeatType = "Standard", AuditoriumId = 1 },
            new() { Id = 2, SeatNumber = "A2", SeatType = "VIP", AuditoriumId = 1 }
        };

        var bookings = new List<Booking>();
        var bookingSeats = new List<BookingSeat>();

        var showtimeRepo = CreateRepositoryMock(showtimes, s => s.Id);
        var seatRepo = CreateRepositoryMock(seats, s => s.Id);
        var bookingRepo = CreateRepositoryMock(bookings, b => b.Id);
        var bookingSeatRepo = CreateRepositoryMock(bookingSeats, bs => bs.Id);

        // A real DbContext cascade-saves a booking's nested BookingSeats along with the booking
        // itself, so subsequent FindAsync calls against the BookingSeat repository see them too.
        // Mirror that here so back-to-back CreateBooking calls correctly see previously booked seats.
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

        var bookingService = new BookingService(
            bookingRepo.Object,
            showtimeRepo.Object,
            seatRepo.Object,
            bookingSeatRepo.Object,
            pricingServiceMock.Object);

        var controller = new BookingsController(bookingService);

        var identity = userId == null
            ? new ClaimsIdentity()
            : new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId) }, "TestAuth");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };

        return controller;
    }

    [Fact]
    public async Task CreateBooking_WithValidStandardAndVipSeats_ReturnsConfirmationWithCorrectInformation()
    {
        var controller = CreateController(vipSurcharge: 50m);
        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1, 2 } };

        var response = await controller.CreateBooking(dto);

        var okResult = Assert.IsType<OkObjectResult>(response);
        var confirmation = Assert.IsType<BookingConfirmationDto>(okResult.Value);

        Assert.Equal("Confirmed", confirmation.Status);
        Assert.Equal(1, confirmation.ShowtimeId);
        Assert.Equal(2, confirmation.Seats.Count);

        var standardSeat = confirmation.Seats.Single(s => s.SeatId == 1);
        Assert.Equal("A1", standardSeat.SeatNumber);
        Assert.Equal("Standard", standardSeat.SeatType);
        Assert.Equal(100m, standardSeat.Price);

        var vipSeat = confirmation.Seats.Single(s => s.SeatId == 2);
        Assert.Equal("A2", vipSeat.SeatNumber);
        Assert.Equal("VIP", vipSeat.SeatType);
        Assert.Equal(150m, vipSeat.Price); // 100 base price + 50 VIP surcharge

        Assert.Equal(250m, confirmation.TotalPrice);
    }

    [Fact]
    public async Task CreateBooking_WithDuplicateSeatIds_ReturnsBadRequestWithClearMessage()
    {
        var controller = CreateController();
        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1, 1 } };

        var response = await controller.CreateBooking(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(response);
        Assert.Equal("Invalid showtime or seat selection.", badRequest.Value);
    }

    [Fact]
    public async Task CreateBooking_WithAlreadyBookedSeat_ReturnsBadRequestWithClearMessage()
    {
        var controller = CreateController();
        var firstDto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1 } };
        var secondDto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1 } };

        var firstResponse = await controller.CreateBooking(firstDto);
        Assert.IsType<OkObjectResult>(firstResponse);

        var secondResponse = await controller.CreateBooking(secondDto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(secondResponse);
        Assert.Equal("Invalid showtime or seat selection.", badRequest.Value);
    }

    [Fact]
    public async Task CreateBooking_WithoutAuthenticatedUser_ReturnsUnauthorized()
    {
        var controller = CreateController(userId: null);
        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1 } };

        var response = await controller.CreateBooking(dto);

        Assert.IsType<UnauthorizedResult>(response);
    }
}
