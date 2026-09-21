using System.Linq.Expressions;
using Moq;
using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;
using NewtonsBiograf.API.Services;

namespace NewtonsBiograf.Tests;

public class ShowtimeServiceTests
{
    [Fact]
    public async Task CreateShowtimeAsync_WithValidData_SavesAndReturnsShowtime()
    {
        var movie = new Movie(1, "Test Film", "Beskrivning", "Action", 120, 15);
        var auditorium = new Auditorium { Id = 1, Name = "Salong 1", Capacity = 50 };

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Showtime, object>>[]>()))
            .ReturnsAsync(new List<Showtime>());
        showtimeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Showtime>())).Returns(Task.CompletedTask);
        showtimeRepositoryMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(true);

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        movieRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(movie);

        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        auditoriumRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(auditorium);

        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        var dto = new ShowtimeDto
        {
            MovieId = 1,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 18, 0, 0),
            BasePrice = 120
        };

        var result = await showtimeService.CreateShowtimeAsync(dto);

        Assert.Equal(1, result.MovieId);
        Assert.Equal(1, result.AuditoriumId);
        Assert.Equal(dto.StartTime, result.StartTime);
        Assert.Equal(120, result.BasePrice);
        showtimeRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Showtime>()), Times.Once);
        showtimeRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateShowtimeAsync_WithNonExistentMovie_ThrowsArgumentException()
    {
        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        movieRepositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Movie?)null);

        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        var dto = new ShowtimeDto
        {
            MovieId = 99,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 18, 0, 0),
            BasePrice = 120
        };

        await Assert.ThrowsAsync<ArgumentException>(() => showtimeService.CreateShowtimeAsync(dto));
    }

    [Fact]
    public async Task CreateShowtimeAsync_WithNonExistentAuditorium_ThrowsArgumentException()
    {
        var movie = new Movie(1, "Test Film", "Beskrivning", "Action", 120, 15);

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        movieRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(movie);

        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        auditoriumRepositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Auditorium?)null);

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        var dto = new ShowtimeDto
        {
            MovieId = 1,
            AuditoriumId = 99,
            StartTime = new DateTime(2026, 10, 1, 18, 0, 0),
            BasePrice = 120
        };

        await Assert.ThrowsAsync<ArgumentException>(() => showtimeService.CreateShowtimeAsync(dto));
    }

    [Fact]
    public async Task CreateShowtimeAsync_WithOverlappingShowtime_ThrowsInvalidOperationException()
    {
        var movie = new Movie(1, "Test Film", "Beskrivning", "Action", 120, 15);
        var auditorium = new Auditorium { Id = 1, Name = "Salong 1", Capacity = 50 };

        var existingShowtime = new Showtime
        {
            Id = 1,
            MovieId = 1,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 18, 0, 0),
            BasePrice = 120,
            Movie = movie
        };

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        movieRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(movie);

        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        auditoriumRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(auditorium);

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Showtime, object>>[]>()))
            .ReturnsAsync(new List<Showtime> { existingShowtime });

        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        // Overlaps with the existing showtime (18:00-20:00): starts at 19:00, same auditorium.
        var dto = new ShowtimeDto
        {
            MovieId = 1,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 19, 0, 0),
            BasePrice = 120
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => showtimeService.CreateShowtimeAsync(dto));
    }
}