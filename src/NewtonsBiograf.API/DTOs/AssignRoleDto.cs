using System.ComponentModel.DataAnnotations;

namespace NewtonsBiograf.API.DTOs;

// Used by admins to assign a role to a user
public class AssignRoleDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;
}