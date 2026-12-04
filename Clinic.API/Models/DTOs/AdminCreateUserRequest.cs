using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Models.DTOs;

public class AdminCreateUserRequest
{
    [Required]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "User";

    public string? Uin { get; set; }

    public string? CodSpec { get; set; }

    public string? Address { get; set; }
}