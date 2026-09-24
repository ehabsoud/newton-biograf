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
        var movie = new Movie(1, "Test Movie", "Description", "Action", 120, 15);
        var auditorium = new Auditorium { Id = 1, Name = "Test Auditorium", Capacity = 50 };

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
        var movie = new Movie(1, "Test Movie", "Description", "Action", 120, 15);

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
        var movie = new Movie(1, "Test Movie", "Description", "Action", 120, 15);
        var auditorium = new Auditorium { Id = 1, Name = "Test Auditorium", Capacity = 50 };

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

    [Fact]
    public async Task UpdateShowtimeAsync_WithValidData_SavesAndReturnsUpdatedShowtime()
    {
        var movie = new Movie(1, "Test Movie", "Description", "Action", 120, 15);
        var auditorium = new Auditorium { Id = 1, Name = "Test Auditorium", Capacity = 50 };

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
        showtimeRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingShowtime);
        // Includes the showtime itself in the auditorium's schedule, to verify that
        // the update excludes it from the overlap check instead of conflicting with itself.
        showtimeRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Showtime, object>>[]>()))
            .ReturnsAsync(new List<Showtime> { existingShowtime });
        showtimeRepositoryMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(true);

        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        // New time (18:30-20:30) still overlaps with the showtime's own original slot (18:00-20:00),
        // which is fine since it's the same showtime being updated.
        var dto = new ShowtimeDto
        {
            MovieId = 1,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 18, 30, 0),
            BasePrice = 150
        };

        var result = await showtimeService.UpdateShowtimeAsync(1, dto);

        Assert.NotNull(result);
        Assert.Equal(dto.StartTime, result!.StartTime);
        Assert.Equal(150, result.BasePrice);
        showtimeRepositoryMock.Verify(r => r.Update(It.IsAny<Showtime>()), Times.Once);
        showtimeRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateShowtimeAsync_WithNonExistentShowtime_ReturnsNull()
    {
        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Showtime?)null);

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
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

        var result = await showtimeService.UpdateShowtimeAsync(99, dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateShowtimeAsync_WithNonExistentMovie_ThrowsArgumentException()
    {
        var existingShowtime = new Showtime
        {
            Id = 1,
            MovieId = 1,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 18, 0, 0),
            BasePrice = 120
        };

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingShowtime);

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        movieRepositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Movie?)null);

        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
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

        await Assert.ThrowsAsync<ArgumentException>(() => showtimeService.UpdateShowtimeAsync(1, dto));
    }

    [Fact]
    public async Task UpdateShowtimeAsync_WithNonExistentAuditorium_ThrowsArgumentException()
    {
        var movie = new Movie(1, "Test Movie", "Description", "Action", 120, 15);

        var existingShowtime = new Showtime
        {
            Id = 1,
            MovieId = 1,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 18, 0, 0),
            BasePrice = 120
        };

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingShowtime);

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        movieRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(movie);

        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        auditoriumRepositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Auditorium?)null);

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

        await Assert.ThrowsAsync<ArgumentException>(() => showtimeService.UpdateShowtimeAsync(1, dto));
    }

    [Fact]
    public async Task UpdateShowtimeAsync_WithOverlappingShowtime_ThrowsInvalidOperationException()
    {
        var movie = new Movie(1, "Test Movie", "Description", "Action", 120, 15);
        var auditorium = new Auditorium { Id = 1, Name = "Test Auditorium", Capacity = 50 };

        var existingShowtime = new Showtime
        {
            Id = 1,
            MovieId = 1,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 18, 0, 0),
            BasePrice = 120
        };

        var otherShowtime = new Showtime
        {
            Id = 2,
            MovieId = 1,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 19, 0, 0),
            BasePrice = 120,
            Movie = movie
        };

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        movieRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(movie);

        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        auditoriumRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(auditorium);

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingShowtime);
        showtimeRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Showtime, object>>[]>()))
            .ReturnsAsync(new List<Showtime> { otherShowtime });

        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        // Overlaps with otherShowtime (19:00-21:00): starts at 19:30, same auditorium.
        var dto = new ShowtimeDto
        {
            MovieId = 1,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 19, 30, 0),
            BasePrice = 120
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => showtimeService.UpdateShowtimeAsync(1, dto));
    }

    [Fact]
public async Task GetAllShowtimesAsync_ReturnsMovieAuditoriumDateAndTime()
{
    var movie = new Movie(1, "Inception", "Test description", "Sci-Fi", 148, 15);
    var auditorium = new Auditorium
    {
        Id = 1,
        Name = "Auditorium 1",
        Capacity = 50
    };

    var startTime = new DateTime(2026, 9, 25, 18, 30, 0);

    var showtime = new Showtime
    {
        Id = 1,
        MovieId = movie.Id,
        AuditoriumId = auditorium.Id,
        StartTime = startTime,
        BasePrice = 120,
        Movie = movie,
        Auditorium = auditorium
    };

    var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
    showtimeRepositoryMock
        .Setup(r => r.GetAllAsync(
            It.IsAny<Expression<Func<Showtime, object>>[]>()))
        .ReturnsAsync(new List<Showtime> { showtime });

    var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
    var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
    var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

    var showtimeService = new ShowtimeService(
        showtimeRepositoryMock.Object,
        movieRepositoryMock.Object,
        auditoriumRepositoryMock.Object,
        bookingRepositoryMock.Object);

    var result = (await showtimeService.GetAllShowtimesAsync()).Single();

    Assert.Equal("Inception", result.MovieTitle);
    Assert.Equal("Auditorium 1", result.AuditoriumName);
    Assert.Equal(new DateTime(2026, 9, 25), result.StartTime.Date);
    Assert.Equal(new TimeSpan(18, 30, 0), result.StartTime.TimeOfDay);
}

    [Fact]
    public async Task GetAllShowtimesAsync_WithDateFilter_ReturnsOnlyMatchingDate()
    {
        var showtimes = new List<Showtime>
        {
            new Showtime
            {
                Id = 1,
                MovieId = 1,
                AuditoriumId = 1,
                StartTime = new DateTime(2026, 9, 22, 14, 0, 0),
                BasePrice = 120,
                Movie = new Movie(1, "Interstellar", "desc", "Sci-Fi", 169, 12),
                Auditorium = new Auditorium { Id = 1, Name = "Auditorium 1" }
            },
            new Showtime
            {
                Id = 2,
                MovieId = 2,
                AuditoriumId = 2,
                StartTime = new DateTime(2026, 9, 23, 18, 0, 0),
                BasePrice = 100,
                Movie = new Movie(2, "Bee Movie", "desc", "Animation", 91, 0),
                Auditorium = new Auditorium { Id = 2, Name = "Auditorium 2" }
            }
        };

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Showtime, object>>[]>()))
            .ReturnsAsync(showtimes);

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        var result = await showtimeService.GetAllShowtimesAsync(date: new DateTime(2026, 9, 22));

        var showtime = Assert.Single(result);
        Assert.Equal(1, showtime.Id);
    }

    [Fact]
    public async Task GetAllShowtimesAsync_WithAuditoriumFilter_ReturnsOnlyMatchingAuditorium()
    {
        var showtimes = new List<Showtime>
        {
            new Showtime
            {
                Id = 1,
                MovieId = 1,
                AuditoriumId = 1,
                StartTime = new DateTime(2026, 9, 22, 14, 0, 0),
                BasePrice = 120,
                Movie = new Movie(1, "Interstellar", "desc", "Sci-Fi", 169, 12),
                Auditorium = new Auditorium { Id = 1, Name = "Auditorium 1" }
            },
            new Showtime
            {
                Id = 2,
                MovieId = 2,
                AuditoriumId = 2,
                StartTime = new DateTime(2026, 9, 22, 18, 0, 0),
                BasePrice = 100,
                Movie = new Movie(2, "Bee Movie", "desc", "Animation", 91, 0),
                Auditorium = new Auditorium { Id = 2, Name = "Auditorium 2" }
            }
        };

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Showtime, object>>[]>()))
            .ReturnsAsync(showtimes);

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        var result = await showtimeService.GetAllShowtimesAsync(auditoriumId: 2);

        var showtime = Assert.Single(result);
        Assert.Equal(2, showtime.Id);
    }

    [Fact]
    public async Task GetAllShowtimesAsync_WithGenreFilter_ReturnsOnlyMatchingGenre()
    {
        var showtimes = new List<Showtime>
        {
            new Showtime
            {
                Id = 1,
                MovieId = 1,
                AuditoriumId = 1,
                StartTime = new DateTime(2026, 9, 22, 14, 0, 0),
                BasePrice = 120,
                Movie = new Movie(1, "Interstellar", "desc", "Sci-Fi", 169, 12),
                Auditorium = new Auditorium { Id = 1, Name = "Auditorium 1" }
            },
            new Showtime
            {
                Id = 2,
                MovieId = 2,
                AuditoriumId = 2,
                StartTime = new DateTime(2026, 9, 22, 18, 0, 0),
                BasePrice = 100,
                Movie = new Movie(2, "Bee Movie", "desc", "Animation", 91, 0),
                Auditorium = new Auditorium { Id = 2, Name = "Auditorium 2" }
            }
        };

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Showtime, object>>[]>()))
            .ReturnsAsync(showtimes);

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        // Confirms genre matching is case-insensitive, matching MovieService's convention.
        var result = await showtimeService.GetAllShowtimesAsync(genre: "sci-fi");

        var showtime = Assert.Single(result);
        Assert.Equal(1, showtime.Id);
    }

    [Fact]
    public async Task GetAllShowtimesAsync_WithCombinedFilters_ReturnsOnlyMatchingAll()
    {
        var showtimes = new List<Showtime>
        {
            new Showtime
            {
                Id = 1,
                MovieId = 1,
                AuditoriumId = 1,
                StartTime = new DateTime(2026, 9, 22, 14, 0, 0),
                BasePrice = 120,
                Movie = new Movie(1, "Interstellar", "desc", "Sci-Fi", 169, 12),
                Auditorium = new Auditorium { Id = 1, Name = "Auditorium 1" }
            },
            // Same auditorium and date as above, but a different genre - should be excluded.
            new Showtime
            {
                Id = 2,
                MovieId = 3,
                AuditoriumId = 1,
                StartTime = new DateTime(2026, 9, 22, 18, 0, 0),
                BasePrice = 100,
                Movie = new Movie(3, "Some Comedy", "desc", "Comedy", 100, 7),
                Auditorium = new Auditorium { Id = 1, Name = "Auditorium 1" }
            }
        };

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Showtime, object>>[]>()))
            .ReturnsAsync(showtimes);

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        var result = await showtimeService.GetAllShowtimesAsync(
            date: new DateTime(2026, 9, 22),
            auditoriumId: 1,
            genre: "Sci-Fi");

        var showtime = Assert.Single(result);
        Assert.Equal(1, showtime.Id);
    }

    [Fact]
    public async Task GetAllShowtimesAsync_WithNoMatchingResults_ReturnsEmptyList()
    {
        var showtimes = new List<Showtime>
        {
            new Showtime
            {
                Id = 1,
                MovieId = 1,
                AuditoriumId = 1,
                StartTime = new DateTime(2026, 9, 22, 14, 0, 0),
                BasePrice = 120,
                Movie = new Movie(1, "Interstellar", "desc", "Sci-Fi", 169, 12),
                Auditorium = new Auditorium { Id = 1, Name = "Auditorium 1" }
            }
        };

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Showtime, object>>[]>()))
            .ReturnsAsync(showtimes);

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        var result = await showtimeService.GetAllShowtimesAsync(genre: "Horror");

        Assert.Empty(result);
    }

    [Fact]
    public async Task DeleteShowtimeAsync_WithNonExistentShowtime_ReturnsFalse()
    {
        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Showtime?)null);

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        var result = await showtimeService.DeleteShowtimeAsync(99);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteShowtimeAsync_WithActiveBookings_ThrowsInvalidOperationException()
    {
        var existingShowtime = new Showtime
        {
            Id = 1,
            MovieId = 1,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 18, 0, 0),
            BasePrice = 120
        };

        var activeBooking = new Booking
        {
            Id = 1,
            ShowtimeId = 1,
            Status = "Confirmed",
            UserId = "user-1"
        };

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingShowtime);

        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        bookingRepositoryMock.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync(new List<Booking> { activeBooking });

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() => showtimeService.DeleteShowtimeAsync(1));
    }

    [Fact]
    public async Task DeleteShowtimeAsync_WithNoActiveBookings_DeletesAndReturnsTrue()
    {
        var existingShowtime = new Showtime
        {
            Id = 1,
            MovieId = 1,
            AuditoriumId = 1,
            StartTime = new DateTime(2026, 10, 1, 18, 0, 0),
            BasePrice = 120
        };

        var showtimeRepositoryMock = new Mock<ICinemaRepository<Showtime>>();
        showtimeRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingShowtime);
        showtimeRepositoryMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(true);

        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        bookingRepositoryMock.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync(new List<Booking>());

        var movieRepositoryMock = new Mock<ICinemaRepository<Movie>>();
        var auditoriumRepositoryMock = new Mock<ICinemaRepository<Auditorium>>();

        var showtimeService = new ShowtimeService(
            showtimeRepositoryMock.Object,
            movieRepositoryMock.Object,
            auditoriumRepositoryMock.Object,
            bookingRepositoryMock.Object);

        var result = await showtimeService.DeleteShowtimeAsync(1);

        Assert.True(result);
        showtimeRepositoryMock.Verify(r => r.Delete(It.IsAny<Showtime>()), Times.Once);
        showtimeRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}