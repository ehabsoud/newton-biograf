using Microsoft.AspNetCore.Mvc;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly UserManager<User> _userManager;

    public AuthController(AuthService authService, UserManager<User> userManager)
    {
        _authService = authService;
        _userManager = userManager;
    }
    
    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest(new { message = "Invalid email or password." });
        }

        var result = await _authService.LoginAsync(dto);

        if (result == null)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        return Ok(result);
    }

    // POST: api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(UserRegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        return Ok(new { message = "User registered successfully." });
    }

    // POST: api/auth/staff
    [Authorize(Roles = "Admin")]
    [HttpPost("staff")]
    public async Task<IActionResult> CreateStaff(CreateStaffDto dto)
    {
        var result = await _authService.CreateStaffAsync(dto);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        return Ok(new { message = "Staff account created successfully." });
    }

    // POST: api/auth/role
    [Authorize(Roles = "Admin")]
    [HttpPost("role")]
    public async Task<IActionResult> AssignRole(AssignRoleDto dto)
    {
        var result = await _authService.AssignRoleAsync(dto);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        return Ok(new { message = "Role assigned successfully." });
    }

    // GET: api/auth/staff
    [Authorize(Roles = "Admin")]
    [HttpGet("staff")]
    public async Task<IActionResult> GetStaff()
    {
        var staff = await _authService.GetStaffAsync();
        return Ok(staff);
    }

    // POST: api/auth/change-password
    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        var result = await _authService.ChangePasswordAsync(user, dto);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        return Ok(new { message = "Password changed successfully." });
    }

    // DELETE: api/auth/account
    [Authorize(Roles = "Customer")]
    [HttpDelete("account")]
    public async Task<IActionResult> DeleteAccount()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        var result = await _authService.DeleteAccountAsync(user);
        return MapDeleteResult(result);
    }

    // DELETE: api/auth/users
    [Authorize(Roles = "Admin")]
    [HttpDelete("users")]
    public async Task<IActionResult> DeleteUser([FromBody] DeleteUserDto dto)
    {
        var result = await _authService.DeleteUserAsync(dto.Email);
        return MapDeleteResult(result);
    }

    private IActionResult MapDeleteResult(DeleteUserResult result) => result switch
    {
        DeleteUserResult.Success => Ok(new { message = "Account deleted successfully." }),
        DeleteUserResult.NotFound => NotFound(new { message = "User not found." }),
        DeleteUserResult.HasActiveBookings => Conflict(new { message = "Cannot delete an account that has upcoming bookings." }),
        DeleteUserResult.CannotDeleteAdmin => BadRequest(new { message = "Admin accounts cannot be deleted." }),
        _ => BadRequest(new { message = "Failed to delete account. Please try again." })
    };
}