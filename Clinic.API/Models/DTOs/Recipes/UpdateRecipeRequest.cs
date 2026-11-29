using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Models.DTOs.Recipes;

public class UpdateRecipeRequest
{
    [Required]
    public DateTime Date { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    [Required]
    public int MedicamentId { get; set; }

    [Required, MaxLength(50)]
    public string Exec { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string MedText { get; set; } = string.Empty;
}
