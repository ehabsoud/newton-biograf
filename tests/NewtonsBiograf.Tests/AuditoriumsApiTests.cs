using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.Tests;

// End-to-end tests of /api/auditoriums: real HTTP requests with real JWTs (role checks and
// model validation included) against an in-memory database that is inspected directly.
public class AuditoriumsApiTests : IClassFixture<CinemaApiFactory>
{
    private readonly CinemaApiFactory _factory;

    public AuditoriumsApiTests(CinemaApiFactory factory)
    {
        _factory = factory;
    }

    // ---- helpers ----

    private static object ValidAuditorium(string name = "Test Auditorium", int capacity = 4) => new
    {
        name,
        capacity,
        seats = new[]
        {
            new { rowNumber = 1, seatNumber = 1, type = "Standard" },
            new { rowNumber = 1, seatNumber = 2, type = "Standard" },
            new { rowNumber = 2, seatNumber = 1, type = "VIP" },
            new { rowNumber = 2, seatNumber = 2, type = "VIP" },
        }
    };

    private async Task<int> CreateAuditoriumAsAdminAsync(string name)
    {
        var admin = await _factory.CreateAdminClientAsync();
        var response = await admin.PostAsJsonAsync("/api/auditoriums", ValidAuditorium(name));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("id").GetInt32();
    }

    private async Task<int> SeedShowtimeAsync(int auditoriumId)
    {
        var showtime = new Showtime
        {
            MovieId = await _factory.QueryDbAsync(db => db.Movies.Select(m => m.Id).FirstAsync()),
            AuditoriumId = auditoriumId,
            StartTime = new DateTime(2031, 1, 1, 18, 0, 0),
            BasePrice = 100m
        };
        await _factory.ExecuteDbAsync(async db =>
        {
            db.Showtimes.Add(showtime);
            await db.SaveChangesAsync();
        });
        return showtime.Id;
    }

    private async Task SeedBookingAsync(int showtimeId)
    {
        await _factory.ExecuteDbAsync(async db =>
        {
            var userId = await db.Users.Select(u => u.Id).FirstAsync();
            db.Bookings.Add(new Booking { UserId = userId, ShowtimeId = showtimeId });
            await db.SaveChangesAsync();
        });
    }

    private Task<int> CountAuditoriumsAsync() =>
        _factory.QueryDbAsync(db => db.Auditoriums.CountAsync());

    private static async Task<string?> ReadMessageAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("message").GetString();
    }

    // ---- read ----

    [Fact]
    public async Task Admin_CanListAuditoriums_IncludingSeededOnes()
    {
        var admin = await _factory.CreateAdminClientAsync();

        var response = await admin.GetAsync("/api/auditoriums");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var list = await response.Content.ReadFromJsonAsync<JsonElement>();
        var names = list.EnumerateArray().Select(a => a.GetProperty("name").GetString()).ToList();
        Assert.Contains("Auditorium 1", names);
        Assert.Contains("Auditorium 2", names);
    }

    [Fact]
    public async Task Admin_CanReadAuditoriumById_WithItsSeats()
    {
        var admin = await _factory.CreateAdminClientAsync();
        var id = await CreateAuditoriumAsAdminAsync("Reading Hall");

        var response = await admin.GetAsync($"/api/auditoriums/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Reading Hall", body.GetProperty("name").GetString());
        Assert.Equal(4, body.GetProperty("capacity").GetInt32());
        Assert.Equal(4, body.GetProperty("seats").GetArrayLength());
    }

    [Fact]
    public async Task ReadingAnUnknownAuditorium_ReturnsNotFound()
    {
        var admin = await _factory.CreateAdminClientAsync();

        var response = await admin.GetAsync("/api/auditoriums/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Anonymous_CanReadAuditoriums_BecauseReadingIsPublic()
    {
        // The frontend lists auditoriums without logging in, so GET is intentionally not restricted.
        var anonymous = _factory.CreateClient();

        var list = await anonymous.GetAsync("/api/auditoriums");
        var single = await anonymous.GetAsync("/api/auditoriums/1");

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, single.StatusCode);
    }

    // ---- create ----

    [Fact]
    public async Task Admin_CanCreateAuditorium_AndItIsPersistedWithItsSeats()
    {
        var admin = await _factory.CreateAdminClientAsync();

        var response = await admin.PostAsJsonAsync("/api/auditoriums", ValidAuditorium("New Auditorium", 4));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var id = body.GetProperty("id").GetInt32();
        Assert.EndsWith($"/api/Auditoriums/{id}", response.Headers.Location!.ToString());

        var saved = await _factory.QueryDbAsync(db =>
            db.Auditoriums.Include(a => a.Seats).SingleAsync(a => a.Id == id));
        Assert.Equal("New Auditorium", saved.Name);
        Assert.Equal(4, saved.Capacity);
        Assert.Equal(4, saved.Seats.Count);
        Assert.Equal(2, saved.Seats.Count(s => s.SeatType == "Standard"));
        Assert.Equal(2, saved.Seats.Count(s => s.SeatType == "VIP"));
        Assert.All(saved.Seats, s => Assert.Equal(id, s.AuditoriumId));
        Assert.Contains(saved.Seats, s => s.RowNumber == 2 && s.SeatNumber == "2" && s.SeatType == "VIP");
    }

    [Fact]
    public async Task Create_WithInvalidSeatType_ReturnsBadRequestAndSavesNothing()
    {
        var admin = await _factory.CreateAdminClientAsync();
        var before = await CountAuditoriumsAsync();

        var response = await admin.PostAsJsonAsync("/api/auditoriums", new
        {
            name = "Invalid seat type",
            capacity = 1,
            seats = new[] { new { rowNumber = 1, seatNumber = 1, type = "Balcony" } }
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Seat type must be Standard or VIP.", await ReadMessageAsync(response));
        Assert.Equal(before, await CountAuditoriumsAsync());
    }

    public static IEnumerable<object[]> InvalidAuditoriumPayloads() => new[]
    {
        new object[] { "empty name", new { name = "", capacity = 10, seats = Array.Empty<object>() } },
        new object[] { "name too long", new { name = new string('x', 101), capacity = 10, seats = Array.Empty<object>() } },
        new object[] { "capacity zero", new { name = "Auditorium", capacity = 0, seats = Array.Empty<object>() } },
        new object[] { "negative capacity", new { name = "Auditorium", capacity = -5, seats = Array.Empty<object>() } },
        new object[] { "capacity above 1000", new { name = "Auditorium", capacity = 1001, seats = Array.Empty<object>() } },
        new object[] { "row number zero", new { name = "Auditorium", capacity = 1, seats = new[] { new { rowNumber = 0, seatNumber = 1, type = "Standard" } } } },
        new object[] { "seat number zero", new { name = "Auditorium", capacity = 1, seats = new[] { new { rowNumber = 1, seatNumber = 0, type = "Standard" } } } },
        new object[] { "missing seat type", new { name = "Auditorium", capacity = 1, seats = new[] { new { rowNumber = 1, seatNumber = 1, type = "" } } } },
    };

    [Theory]
    [MemberData(nameof(InvalidAuditoriumPayloads))]
    public async Task Create_WithInvalidData_ReturnsBadRequestAndSavesNothing(string scenario, object payload)
    {
        _ = scenario; // only used to label the test case in the results
        var admin = await _factory.CreateAdminClientAsync();
        var before = await CountAuditoriumsAsync();

        var response = await admin.PostAsJsonAsync("/api/auditoriums", payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await CountAuditoriumsAsync());
    }

    // ---- update ----

    [Fact]
    public async Task Admin_CanUpdateAuditorium_AndTheChangesAreSavedAndSeatsReplaced()
    {
        var admin = await _factory.CreateAdminClientAsync();
        var id = await CreateAuditoriumAsAdminAsync("Before");

        var response = await admin.PutAsJsonAsync($"/api/auditoriums/{id}", new
        {
            name = "After",
            capacity = 2,
            seats = new[]
            {
                new { rowNumber = 1, seatNumber = 1, type = "VIP" },
                new { rowNumber = 1, seatNumber = 2, type = "VIP" },
            }
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var saved = await _factory.QueryDbAsync(db =>
            db.Auditoriums.Include(a => a.Seats).SingleAsync(a => a.Id == id));
        Assert.Equal("After", saved.Name);
        Assert.Equal(2, saved.Capacity);
        Assert.Equal(2, saved.Seats.Count);
        Assert.All(saved.Seats, s => Assert.Equal("VIP", s.SeatType));

        // The old seats must be gone from the table, not just detached from the auditorium.
        var seatRows = await _factory.QueryDbAsync(db => db.Seats.CountAsync(s => s.AuditoriumId == id));
        Assert.Equal(2, seatRows);
    }

    [Fact]
    public async Task Update_WithInvalidSeatType_ReturnsBadRequestAndKeepsTheOldData()
    {
        var admin = await _factory.CreateAdminClientAsync();
        var id = await CreateAuditoriumAsAdminAsync("Unchanged");

        var response = await admin.PutAsJsonAsync($"/api/auditoriums/{id}", new
        {
            name = "Should Not Be Saved",
            capacity = 1,
            seats = new[] { new { rowNumber = 1, seatNumber = 1, type = "Balcony" } }
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var saved = await _factory.QueryDbAsync(db =>
            db.Auditoriums.Include(a => a.Seats).SingleAsync(a => a.Id == id));
        Assert.Equal("Unchanged", saved.Name);
        Assert.Equal(4, saved.Seats.Count);
    }

    [Theory]
    [MemberData(nameof(InvalidAuditoriumPayloads))]
    public async Task Update_WithInvalidData_ReturnsBadRequestAndKeepsTheOldData(string scenario, object payload)
    {
        _ = scenario;
        var admin = await _factory.CreateAdminClientAsync();
        var id = await CreateAuditoriumAsAdminAsync("Retained");

        var response = await admin.PutAsJsonAsync($"/api/auditoriums/{id}", payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var saved = await _factory.QueryDbAsync(db =>
            db.Auditoriums.Include(a => a.Seats).SingleAsync(a => a.Id == id));
        Assert.Equal("Retained", saved.Name);
        Assert.Equal(4, saved.Capacity);
        Assert.Equal(4, saved.Seats.Count);
    }

    [Fact]
    public async Task Update_OfUnknownAuditorium_ReturnsNotFound()
    {
        var admin = await _factory.CreateAdminClientAsync();

        var response = await admin.PutAsJsonAsync("/api/auditoriums/99999", ValidAuditorium());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---- delete ----

    [Fact]
    public async Task Admin_CanDeleteAuditoriumWithoutShowtimes_AndItsSeatsAreRemovedToo()
    {
        var admin = await _factory.CreateAdminClientAsync();
        var id = await CreateAuditoriumAsAdminAsync("To Be Deleted");

        var response = await admin.DeleteAsync($"/api/auditoriums/{id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(await _factory.QueryDbAsync(db => db.Auditoriums.AnyAsync(a => a.Id == id)));
        Assert.Equal(0, await _factory.QueryDbAsync(db => db.Seats.CountAsync(s => s.AuditoriumId == id)));
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/auditoriums/{id}")).StatusCode);
    }

    [Fact]
    public async Task Delete_OfAuditoriumWithShowtimeWithoutBookings_IsBlockedWithClearMessage()
    {
        var admin = await _factory.CreateAdminClientAsync();
        var id = await CreateAuditoriumAsAdminAsync("Has Showtime");
        var showtimeId = await SeedShowtimeAsync(id);

        var response = await admin.DeleteAsync($"/api/auditoriums/{id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(
            "Cannot delete an auditorium that has showtimes. Remove or move its showtimes first.",
            await ReadMessageAsync(response));
        Assert.True(await _factory.QueryDbAsync(db => db.Auditoriums.AnyAsync(a => a.Id == id)));
        Assert.True(await _factory.QueryDbAsync(db => db.Showtimes.AnyAsync(s => s.Id == showtimeId)));
        Assert.Equal(4, await _factory.QueryDbAsync(db => db.Seats.CountAsync(s => s.AuditoriumId == id)));
    }

    [Fact]
    public async Task Delete_OfAuditoriumWithShowtimeWithBookings_IsBlockedAndKeepsShowtimeAndBookings()
    {
        var admin = await _factory.CreateAdminClientAsync();
        var id = await CreateAuditoriumAsAdminAsync("Has Booking");
        var showtimeId = await SeedShowtimeAsync(id);
        await SeedBookingAsync(showtimeId);

        var response = await admin.DeleteAsync($"/api/auditoriums/{id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.True(await _factory.QueryDbAsync(db => db.Auditoriums.AnyAsync(a => a.Id == id)));
        Assert.True(await _factory.QueryDbAsync(db => db.Showtimes.AnyAsync(s => s.Id == showtimeId)));
        Assert.Equal(1, await _factory.QueryDbAsync(db => db.Bookings.CountAsync(b => b.ShowtimeId == showtimeId)));
    }

    [Fact]
    public async Task Delete_OfSeededAuditoriumWithShowtimes_IsBlocked()
    {
        var admin = await _factory.CreateAdminClientAsync();
        var seededId = await _factory.QueryDbAsync(db =>
            db.Auditoriums.Where(a => a.Name == "Auditorium 1").Select(a => a.Id).SingleAsync());

        var response = await admin.DeleteAsync($"/api/auditoriums/{seededId}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.True(await _factory.QueryDbAsync(db => db.Auditoriums.AnyAsync(a => a.Id == seededId)));
    }

    [Fact]
    public async Task Delete_BecomesPossibleOnceTheShowtimesAreRemoved()
    {
        var admin = await _factory.CreateAdminClientAsync();
        var id = await CreateAuditoriumAsAdminAsync("Emptied Auditorium");
        var showtimeId = await SeedShowtimeAsync(id);
        Assert.Equal(HttpStatusCode.Conflict, (await admin.DeleteAsync($"/api/auditoriums/{id}")).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/showtimes/{showtimeId}")).StatusCode);
        var response = await admin.DeleteAsync($"/api/auditoriums/{id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(await _factory.QueryDbAsync(db => db.Auditoriums.AnyAsync(a => a.Id == id)));
    }

    [Fact]
    public async Task Delete_OfUnknownAuditorium_ReturnsNotFound()
    {
        var admin = await _factory.CreateAdminClientAsync();

        var response = await admin.DeleteAsync("/api/auditoriums/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---- access control: only Admin may create, update and delete ----

    public static IEnumerable<object[]> DeniedCallers() => new[]
    {
        new object[] { "anonymous", HttpStatusCode.Unauthorized },
        new object[] { "staff", HttpStatusCode.Forbidden },
        new object[] { "customer", HttpStatusCode.Forbidden },
    };

    private async Task<HttpClient> CreateClientForCallerAsync(string caller) => caller switch
    {
        "anonymous" => _factory.CreateClient(),
        "staff" => await _factory.CreateStaffClientAsync(),
        "customer" => await _factory.CreateCustomerClientAsync(),
        _ => throw new ArgumentException(caller)
    };

    [Theory]
    [MemberData(nameof(DeniedCallers))]
    public async Task Create_IsDeniedForNonAdmins_AndSavesNothing(string caller, HttpStatusCode expected)
    {
        var client = await CreateClientForCallerAsync(caller);
        var before = await CountAuditoriumsAsync();

        var response = await client.PostAsJsonAsync("/api/auditoriums", ValidAuditorium("Unauthorized"));

        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(before, await CountAuditoriumsAsync());
        Assert.False(await _factory.QueryDbAsync(db => db.Auditoriums.AnyAsync(a => a.Name == "Unauthorized")));
    }

    [Theory]
    [MemberData(nameof(DeniedCallers))]
    public async Task Update_IsDeniedForNonAdmins_AndChangesNothing(string caller, HttpStatusCode expected)
    {
        var id = await CreateAuditoriumAsAdminAsync("Protected Auditorium");
        var client = await CreateClientForCallerAsync(caller);

        var response = await client.PutAsJsonAsync($"/api/auditoriums/{id}", ValidAuditorium("Changed By Unauthorized", 4));

        Assert.Equal(expected, response.StatusCode);
        var saved = await _factory.QueryDbAsync(db => db.Auditoriums.SingleAsync(a => a.Id == id));
        Assert.Equal("Protected Auditorium", saved.Name);
    }

    [Theory]
    [MemberData(nameof(DeniedCallers))]
    public async Task Delete_IsDeniedForNonAdmins_AndDeletesNothing(string caller, HttpStatusCode expected)
    {
        var id = await CreateAuditoriumAsAdminAsync("Protected From Deletion");
        var client = await CreateClientForCallerAsync(caller);

        var response = await client.DeleteAsync($"/api/auditoriums/{id}");

        Assert.Equal(expected, response.StatusCode);
        Assert.True(await _factory.QueryDbAsync(db => db.Auditoriums.AnyAsync(a => a.Id == id)));
    }
}