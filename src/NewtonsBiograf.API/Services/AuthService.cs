using Microsoft.AspNetCore.Identity;
using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Services;

// Result of attempting to delete a user account
public enum DeleteUserResult
{
    Success,
    NotFound,
    HasActiveBookings,
    CannotDeleteAdmin,
    Failed
}

public class AuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly ICinemaRepository<Booking> _bookingRepository;

    public AuthService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        ITokenService tokenService,
        ICinemaRepository<Booking> bookingRepository)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _bookingRepository = bookingRepository;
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

    // Changes the password for the given (currently authenticated) user.
    public async Task<IdentityResult> ChangePasswordAsync(User user, ChangePasswordDto dto)
    {
        return await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
    }

    // Deletes the given (currently authenticated) user's own account.
    public async Task<DeleteUserResult> DeleteAccountAsync(User user)
    {
        return await DeleteUserInternalAsync(user);
    }

    // Deletes a staff or customer account by email. Used by admins to manage
    // other users' accounts - Admin accounts cannot be deleted this way, to
    // avoid locking everyone out.
    public async Task<DeleteUserResult> DeleteUserAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return DeleteUserResult.NotFound;
        }

        if (await _userManager.IsInRoleAsync(user, UserRoles.Admin))
        {
            return DeleteUserResult.CannotDeleteAdmin;
        }

        return await DeleteUserInternalAsync(user);
    }

    // Blocks deletion if the user has non-cancelled bookings for showtimes
    // that haven't happened yet, so past/already-watched bookings don't
    // permanently prevent someone from deleting their account.
    private async Task<DeleteUserResult> DeleteUserInternalAsync(User user)
    {
        var now = DateTime.Now;
        var upcomingBookings = await _bookingRepository.FindAsync(b =>
            b.UserId == user.Id &&
            b.Status != "Cancelled" &&
            b.Showtime.StartTime > now);

        if (upcomingBookings.Any())
        {
            return DeleteUserResult.HasActiveBookings;
        }

        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded ? DeleteUserResult.Success : DeleteUserResult.Failed;
    }
}