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
}