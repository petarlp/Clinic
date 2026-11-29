using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Models.DTOs.Medicaments;

public class CreateMedicamentRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
}
