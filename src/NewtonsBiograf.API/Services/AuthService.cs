using Microsoft.AspNetCore.Identity;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Services;

public class AuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ITokenService _tokenService;

    public AuthService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
    }
    
    // Authenticates user and returns JWT token
    public async Task<object?> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return null;
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if (!result.Succeeded)
        {
            return null;
        }

        var token = await _tokenService.GenerateTokenAsync(user);

        // The frontend needs the role to gate admin-only routes (e.g. ProtectedRoute's
        // requireRole check) - without it, role-based redirects can never match.
        // Users are only ever assigned one role by this API, so the first is enough.
        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? string.Empty;

        return new
        {
            token,
            email = user.Email,
            fullName = user.FullName,
            role
        };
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

    // Assigns a role to an existing user, replacing any role(s) they already have.
    // AddToRoleAsync alone would stack roles instead of replacing them - e.g. a
    // Customer promoted to Admin would keep the Customer role too, and
    // LoginAsync's roles.FirstOrDefault() could then return either one.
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

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Count > 0)
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                return removeResult;
            }
        }

        return await _userManager.AddToRoleAsync(user, dto.Role);
    }
    
    public async Task<List<StaffDto>> GetStaffAsync()
    {
        var staff = await _userManager.GetUsersInRoleAsync(UserRoles.Staff);
        var admins = await _userManager.GetUsersInRoleAsync(UserRoles.Admin);

        var result = new List<StaffDto>();

        foreach (var user in staff)
        {
            result.Add(new StaffDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = UserRoles.Staff
            });
        }

        foreach (var user in admins)
        {
            result.Add(new StaffDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = UserRoles.Admin
            });
        }

        return result;
    }
}