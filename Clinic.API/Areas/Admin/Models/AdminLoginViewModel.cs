
using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Areas.Admin.Models;

public class AdminLoginViewModel
{
    [Required(ErrorMessage = "Въведете имейл.")]
    [EmailAddress(ErrorMessage = "Невалиден имейл.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Въведете парола.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

