using Microsoft.AspNetCore.Identity;

namespace NewtonsBiograf.API.Models;

public class User : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}