using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Models.DTOs.Medicaments;

public class UpdateMedicamentRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
}
