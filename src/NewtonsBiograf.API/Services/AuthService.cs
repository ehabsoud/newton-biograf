using Microsoft.AspNetCore.Identity;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Services;

public class AuthService
{
    private readonly UserManager<User> _userManager;

    public AuthService(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    // Registers a new customer account
    public async Task<IdentityResult> RegisterAsync(UserRegisterDto dto)
    {
        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            UserName = dto.Email
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, UserRoles.Customer);
        }

        return result;
    }

    // Creates a new staff account
    public async Task<IdentityResult> CreateStaffAsync(CreateStaffDto dto)
    {
        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            UserName = dto.Email
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, UserRoles.Staff);
        }

        return result;
    }

    // Assigns a role to an existing user
    public async Task<IdentityResult> AssignRoleAsync(AssignRoleDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        if (user == null)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = "User not found."
                });
        }

        return await _userManager.AddToRoleAsync(user, dto.Role);
    }
}