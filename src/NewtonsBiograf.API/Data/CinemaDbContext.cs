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
}