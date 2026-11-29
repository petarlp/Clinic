using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Models.DTOs.Mkbs;

public class UpdateMkbRequest
{
    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Text { get; set; } = string.Empty;
}