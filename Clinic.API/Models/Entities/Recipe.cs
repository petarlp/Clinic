
using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Models.Entities;

public class Recipe
{
    public int Id { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    [Required]
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    [Required]
    public int MedicamentId { get; set; }
    public Medicament Medicament { get; set; } = null!;

    [Required, MaxLength(50)]
    public string Exec { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string MedText { get; set; } = string.Empty;

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public ApplicationUser Owner { get; set; } = null!;
}
