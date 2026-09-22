using Moq;
using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;
using NewtonsBiograf.API.Services;

namespace NewtonsBiograf.Tests;

public class MovieServiceTests
{
    [Fact]
    public async Task CreateMovieAsync_WithValidData_SavesAndReturnsMovie()
    {
        var repositoryMock = new Mock<ICinemaRepository<Movie>>();
        repositoryMock.Setup(r => r.AddAsync(It.IsAny<Movie>())).Returns(Task.CompletedTask);
        repositoryMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(true);

        var movieService = new MovieService(repositoryMock.Object);

        var dto = new MovieDto
        {
            Title = "Test Film",
            Description = "En testfilm",
            Genre = "Action",
            DurationMinutes = 120,
            AgeRating = 15
        };

        var result = await movieService.CreateMovieAsync(dto);

        Assert.Equal("Test Film", result.Title);
        Assert.Equal("Action", result.Genre);
        Assert.Equal(120, result.DurationMinutes);
        Assert.Equal(15, result.AgeRating);
        repositoryMock.Verify(r => r.AddAsync(It.IsAny<Movie>()), Times.Once);
        repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetMovieByIdAsync_WithExistingId_ReturnsMovie()
    {
        var movie = new Movie(1, "Befintlig Film", "Beskrivning", "Drama", 100, 11);

        var repositoryMock = new Mock<ICinemaRepository<Movie>>();
        repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(movie);

        var movieService = new MovieService(repositoryMock.Object);

        var result = await movieService.GetMovieByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Befintlig Film", result!.Title);
        Assert.Equal("Drama", result.Genre);
    }

    [Fact]
    public async Task GetMovieByIdAsync_WithNonExistentId_ReturnsNull()
    {
        var repositoryMock = new Mock<ICinemaRepository<Movie>>();
        repositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Movie?)null);

        var movieService = new MovieService(repositoryMock.Object);

        var result = await movieService.GetMovieByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateMovieAsync_WithExistingId_UpdatesAndReturnsMovie()
    {
        var existingMovie = new Movie(1, "Gammal Titel", "Gammal beskrivning", "Komedi", 90, 7);

        var repositoryMock = new Mock<ICinemaRepository<Movie>>();
        repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingMovie);
        repositoryMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(true);

        var movieService = new MovieService(repositoryMock.Object);

        var dto = new MovieDto
        {
            Title = "Ny Titel",
            Description = "Ny beskrivning",
            Genre = "Thriller",
            DurationMinutes = 110,
            AgeRating = 15
        };

        var result = await movieService.UpdateMovieAsync(1, dto);

        Assert.NotNull(result);
        Assert.Equal("Ny Titel", result!.Title);
        Assert.Equal("Thriller", result.Genre);
        Assert.Equal(110, result.DurationMinutes);
        Assert.Equal(15, result.AgeRating);
        repositoryMock.Verify(r => r.Update(existingMovie), Times.Once);
        repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateMovieAsync_WithNonExistentId_ReturnsNull()
    {
        var repositoryMock = new Mock<ICinemaRepository<Movie>>();
        repositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Movie?)null);

        var movieService = new MovieService(repositoryMock.Object);

        var dto = new MovieDto { Title = "Titel", Description = "Beskrivning", Genre = "Genre", DurationMinutes = 100, AgeRating = 12 };

        var result = await movieService.UpdateMovieAsync(99, dto);

        Assert.Null(result);
        repositoryMock.Verify(r => r.Update(It.IsAny<Movie>()), Times.Never);
        repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteMovieAsync_WithExistingId_DeletesAndReturnsTrue()
    {
        var movie = new Movie(1, "Film Att Ta Bort", "Beskrivning", "Skräck", 95, 15);

        var repositoryMock = new Mock<ICinemaRepository<Movie>>();
        repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(movie);
        repositoryMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(true);

        var movieService = new MovieService(repositoryMock.Object);

        var result = await movieService.DeleteMovieAsync(1);

        Assert.True(result);
        repositoryMock.Verify(r => r.Delete(movie), Times.Once);
        repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteMovieAsync_WithNonExistentId_ReturnsFalse()
    {
        var repositoryMock = new Mock<ICinemaRepository<Movie>>();
        repositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Movie?)null);

        var movieService = new MovieService(repositoryMock.Object);

        var result = await movieService.DeleteMovieAsync(99);

        Assert.False(result);
        repositoryMock.Verify(r => r.Delete(It.IsAny<Movie>()), Times.Never);
        repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task GetAllMoviesAsync_ReturnsAllMoviesWithCorrectDetails()
    {
        var movies = new List<Movie>
    {
        new Movie(
            1,
            "Inception",
            "A thief enters people's dreams.",
            "Sci-Fi",
            148,
            15
        ),
        new Movie(
            2,
            "The Lion King",
            "A young lion must reclaim his kingdom.",
            "Animation",
            88,
            7
        )
    };

        var repositoryMock = new Mock<ICinemaRepository<Movie>>();

        repositoryMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Movie, bool>>>()))
            .ReturnsAsync(movies);

        var movieService = new MovieService(repositoryMock.Object);

        var result = (await movieService.GetAllMoviesAsync()).ToList();

        Assert.Equal(2, result.Count);

        Assert.Equal("Inception", result[0].Title);
        Assert.Equal("Sci-Fi", result[0].Genre);
        Assert.Equal(15, result[0].AgeRating);
        Assert.Equal(148, result[0].DurationMinutes);
        Assert.Equal("A thief enters people's dreams.", result[0].Description);

        Assert.Equal("The Lion King", result[1].Title);
        Assert.Equal("Animation", result[1].Genre);
        Assert.Equal(7, result[1].AgeRating);
        Assert.Equal(88, result[1].DurationMinutes);
        Assert.Equal("A young lion must reclaim his kingdom.", result[1].Description);
    }
}