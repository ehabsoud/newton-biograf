using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Data;

public static class DbInitializer
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = [UserRoles.Admin, UserRoles.Staff, UserRoles.Customer];
            
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
    }
    
    public static async Task SeedDataAsync(CinemaDbContext context, UserManager<User> userManager)
    {
        // Avoid re-seeding if data already exists (e.g. server restarted)
        if (await context.Movies.AnyAsync())
            return;

        // Test users, one per role
        var admin = new User
        {
            UserName = "admin@newtonsbiograf.com",
            Email = "admin@newtonsbiograf.com",
            FullName = "Admin Adminson",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(admin, "Admin123!");
        await userManager.AddToRoleAsync(admin, UserRoles.Admin);

        var staff = new User
        {
            UserName = "staff@newtonsbiograf.com",
            Email = "staff@newtonsbiograf.com",
            FullName = "Sam Staff",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(staff, "Staff123!");
        await userManager.AddToRoleAsync(staff, UserRoles.Staff);

        var customer = new User
        {
            UserName = "customer@newtonsbiograf.com",
            Email = "customer@newtonsbiograf.com",
            FullName = "Chris Customer",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(customer, "Customer123!");
        await userManager.AddToRoleAsync(customer, UserRoles.Customer);
        
        // Movies
        var movie1 = new Movie(
            0,
            "Harry Potter and the Philosopher's Stone",
            "An orphaned boy learns on his eleventh birthday that he is a wizard, and is invited to study at Hogwarts " +
            "School of Witchcraft and Wizardry, where he uncovers a dark secret tied to his past.",
            "Fantasy",
            152,
            7);

        var movie2 = new Movie(
            0,
            "Interstellar",
            "With Earth becoming uninhabitable, a former pilot leads a team of explorers through a wormhole in a " +
            "desperate search for a new home among the stars.",
            "Sci-Fi",
            169,
            11);

        var movie3 = new Movie(
            0,
            "Bee Movie",
            "A newly graduated bee leaves the hive for the first time, befriends a human, and discovers that people have" +
            " been harvesting honey for profit — so he decides to sue the entire human race.",
            "Animation/Comedy",
            91,
            7);
        
        context.Movies.AddRange(movie1, movie2, movie3);
        await context.SaveChangesAsync();
        
        // Auditoriums with seats (Standard rows 1-2, VIP row 3)
        var auditorium1 = new Auditorium { Name = "Auditorium 1", Capacity = 30 };
        for (int row = 1; row <= 3; row++)
        {
            for (int seatNum = 1; seatNum <= 10; seatNum++)
            {
                auditorium1.Seats.Add(new Seat
                {
                    RowNumber = row,
                    SeatNumber = seatNum.ToString(),
                    SeatType = row == 3 ? "VIP" : "Standard",
                    IsAvailable = true
                });
            }
        }

        var auditorium2 = new Auditorium { Name = "Auditorium 2", Capacity = 20 };
        for (int row = 1; row <= 2; row++)
        {
            for (int seatNum = 1; seatNum <= 10; seatNum++)
            {
                auditorium2.Seats.Add(new Seat
                {
                    RowNumber = row,
                    SeatNumber = seatNum.ToString(),
                    SeatType = row == 2 ? "VIP" : "Standard",
                    IsAvailable = true
                });
            }
        }

        context.Auditoriums.AddRange(auditorium1, auditorium2);
        await context.SaveChangesAsync();

        // VIP pricing settings (Id must be 1, matching PricingService's fixed lookup)
        const decimal vipSurcharge = 50;
        context.PricingSettings.Add(new PricingSettings { Id = 1, VipSurcharge = vipSurcharge });
        await context.SaveChangesAsync();

        // Showtimes (no overlaps within the same auditorium)
        var showtimes = new List<Showtime>
        {
            new() { MovieId = movie1.Id, AuditoriumId = auditorium1.Id, StartTime = new DateTime(2026, 9, 22, 14, 0, 0), BasePrice = 120 },
            new() { MovieId = movie2.Id, AuditoriumId = auditorium1.Id, StartTime = new DateTime(2026, 9, 22, 19, 0, 0), BasePrice = 120 },
            new() { MovieId = movie1.Id, AuditoriumId = auditorium1.Id, StartTime = new DateTime(2026, 9, 23, 18, 0, 0), BasePrice = 120 },
            new() { MovieId = movie3.Id, AuditoriumId = auditorium2.Id, StartTime = new DateTime(2026, 9, 22, 15, 0, 0), BasePrice = 100 },
            new() { MovieId = movie3.Id, AuditoriumId = auditorium2.Id, StartTime = new DateTime(2026, 9, 23, 17, 0, 0), BasePrice = 100 },
        };

        context.Showtimes.AddRange(showtimes);
        await context.SaveChangesAsync();
        
        // Example booking for the test customer (first showtime, one standard + one VIP seat)
        var bookedShowtime = showtimes[0];
        var standardSeat = auditorium1.Seats.First(s => s.RowNumber == 1 && s.SeatNumber == "1");
        var vipSeat = auditorium1.Seats.First(s => s.RowNumber == 3 && s.SeatNumber == "1");

        var booking = new Booking
        {
            UserId = customer.Id,
            ShowtimeId = bookedShowtime.Id,
            Status = "Confirmed",
            BookingDate = DateTime.UtcNow
        };
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();

        context.BookingSeats.AddRange(
            new BookingSeat { BookingId = booking.Id, SeatId = standardSeat.Id, ShowtimeId = bookedShowtime.Id, Price = bookedShowtime.BasePrice, IsActive = true },
            new BookingSeat { BookingId = booking.Id, SeatId = vipSeat.Id, ShowtimeId = bookedShowtime.Id, Price = bookedShowtime.BasePrice + vipSurcharge, IsActive = true }
        );
        await context.SaveChangesAsync();
        
        var secondBookedShowtime = showtimes[3];
        var secondSeat = auditorium2.Seats.First(s => s.RowNumber == 1 && s.SeatNumber == "2");

        var secondBooking = new Booking { UserId = customer.Id, ShowtimeId = secondBookedShowtime.Id, Status = "Confirmed", BookingDate = DateTime.UtcNow };
        context.Bookings.Add(secondBooking);
        await context.SaveChangesAsync();

        context.BookingSeats.Add(
            new BookingSeat { BookingId = secondBooking.Id, SeatId = secondSeat.Id, ShowtimeId = secondBookedShowtime.Id, Price = secondBookedShowtime.BasePrice, IsActive = true }
        );
        await context.SaveChangesAsync();
    }
}