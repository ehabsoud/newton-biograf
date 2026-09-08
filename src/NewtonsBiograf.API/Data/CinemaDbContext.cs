using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Data;

public class CinemaDbContext : IdentityDbContext<User>
{
    public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options)
    {

    }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Auditorium> Auditoriums { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<Showtime> Showtimes { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<BookingSeat> BookingSeats { get; set; }
    public DbSet<PricingSettings> PricingSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<BookingSeat>()
            .HasIndex(bookingSeat => new
            {
                bookingSeat.ShowtimeId,
                bookingSeat.SeatId
            })
            .IsUnique()
            .HasFilter("\"IsActive\" = 1");
    }
}