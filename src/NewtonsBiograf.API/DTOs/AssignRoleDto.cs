namespace NewtonsBiograf.API.DTOs;

// Used by admins to assign a role to a user
public class AssignRoleDto
{
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}