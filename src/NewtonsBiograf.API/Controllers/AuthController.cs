using Microsoft.AspNetCore.Mvc;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Services;
using Microsoft.AspNetCore.Authorization;

namespace NewtonsBiograf.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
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
}