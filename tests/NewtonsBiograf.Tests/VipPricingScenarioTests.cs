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

// End-to-end style tests that wire BookingService/BookingsController to a real PricingService
// (rather than a mocked IPricingService, as BookingServiceTests/BookingsControllerTests use), so
// an admin's VIP surcharge update is proven to flow all the way through to what a customer is
// actually charged and shown when booking a VIP seat.
public class VipPricingScenarioTests
{
    private const string UserId = "user-1";

    private static (PricingService PricingService, BookingsController BookingsController) CreateScenario(
        List<PricingSettings>? existingPricingSettings = null)
    {
        var showtimes = new List<Showtime>
        {
            new() { Id = 1, MovieId = 1, AuditoriumId = 1, StartTime = DateTime.UtcNow.AddDays(1), BasePrice = 120m }
        };

        var seats = new List<Seat>
        {
            new() { Id = 1, SeatNumber = "A1", SeatType = "Standard", AuditoriumId = 1 },
            new() { Id = 2, SeatNumber = "A2", SeatType = "VIP", AuditoriumId = 1 }
        };

        var bookings = new List<Booking>();
        var bookingSeats = new List<BookingSeat>();
        var pricingSettings = existingPricingSettings ?? new List<PricingSettings>();

        var showtimeRepo = CreateRepositoryMock(showtimes, s => s.Id);
        var seatRepo = CreateRepositoryMock(seats, s => s.Id);
        var bookingRepo = CreateRepositoryMock(bookings, b => b.Id);
        var bookingSeatRepo = CreateRepositoryMock(bookingSeats, bs => bs.Id);
        var pricingSettingsRepo = CreateRepositoryMock(pricingSettings, s => s.Id);

        bookingRepo.Setup(r => r.AddAsync(It.IsAny<Booking>()))
            .Callback<Booking>(booking =>
            {
                bookings.Add(booking);
                bookingSeats.AddRange(booking.BookingSeats);
            })
            .Returns(Task.CompletedTask);

        var pricingService = new PricingService(pricingSettingsRepo.Object);

        var bookingService = new BookingService(
            bookingRepo.Object,
            showtimeRepo.Object,
            seatRepo.Object,
            bookingSeatRepo.Object,
            pricingService);

        var bookingsController = new BookingsController(bookingService);

        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, UserId) }, "TestAuth");
        bookingsController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };

        return (pricingService, bookingsController);
    }

    [Fact]
    public async Task AdminUpdatesVipSurcharge_ThenCustomerBooksVipSeat_SurchargeIsAppliedAndShownSeparatelyInPriceSummary()
    {
        var (pricingService, bookingsController) = CreateScenario();

        // Admin sets the global VIP surcharge before any booking happens.
        await pricingService.UpdateVipSurchargeAsync(new PricingSettingsDto { VipSurcharge = 80m });

        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 1, 2 } };
        var response = await bookingsController.CreateBooking(dto);

        var okResult = Assert.IsType<OkObjectResult>(response);
        var confirmation = Assert.IsType<BookingConfirmationDto>(okResult.Value);

        var standardSeat = confirmation.Seats.Single(s => s.SeatType == "Standard");
        var vipSeat = confirmation.Seats.Single(s => s.SeatType == "VIP");

        // The price summary breaks the VIP price out separately from the standard seat price.
        Assert.Equal(120m, standardSeat.Price);
        Assert.Equal(200m, vipSeat.Price); // 120 base price + 80 admin-configured VIP surcharge
        Assert.NotEqual(standardSeat.Price, vipSeat.Price);
        Assert.Equal(320m, confirmation.TotalPrice);
    }

    [Fact]
    public async Task AdminRevisesVipSurchargeAfterItWasAlreadySet_NextVipBooking_UsesTheNewlyUpdatedSurcharge()
    {
        var existingSettings = new List<PricingSettings> { new() { Id = 1, VipSurcharge = 30m } };
        var (pricingService, bookingsController) = CreateScenario(existingSettings);

        await pricingService.UpdateVipSurchargeAsync(new PricingSettingsDto { VipSurcharge = 65m });

        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 2 } };
        var response = await bookingsController.CreateBooking(dto);

        var okResult = Assert.IsType<OkObjectResult>(response);
        var confirmation = Assert.IsType<BookingConfirmationDto>(okResult.Value);

        var vipSeat = confirmation.Seats.Single();
        Assert.Equal(185m, vipSeat.Price); // 120 base price + 65 updated surcharge, not the stale 30
    }

    [Fact]
    public async Task NoAdminUpdateYet_VipSeat_UsesDefaultZeroSurchargeSoOnlyBasePriceIsCharged()
    {
        var (_, bookingsController) = CreateScenario();

        var dto = new CreateBookingDto { ShowtimeId = 1, SeatIds = new List<int> { 2 } };
        var response = await bookingsController.CreateBooking(dto);

        var okResult = Assert.IsType<OkObjectResult>(response);
        var confirmation = Assert.IsType<BookingConfirmationDto>(okResult.Value);

        var vipSeat = confirmation.Seats.Single();
        Assert.Equal("VIP", vipSeat.SeatType);
        Assert.Equal(120m, vipSeat.Price); // no surcharge configured yet, so only the base price applies
    }
}
