using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Areas.Admin.Models;

public class AdminUserEditViewModel
{
    [Required]
    public string Id { get; set; } = "";

    [Required(ErrorMessage = "Въведете собствено име.")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Въведете фамилия.")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Въведете имейл.")]
    [EmailAddress(ErrorMessage = "Невалиден имейл.")]
    public string Email { get; set; } = "";

    [Required]
    public string Role { get; set; } = "User";

    [MinLength(6, ErrorMessage = "Новата парола трябва да е поне 6 символа.")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    public string Uin { get; set; } = "";

    public string CodSpec { get; set; } = "";

    public string Address { get; set; } = "";
}