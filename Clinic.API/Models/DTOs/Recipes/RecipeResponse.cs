namespace Clinic.API.Models.DTOs.Recipes;

public class RecipeResponse
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;

    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;

    public int MedicamentId { get; set; }
    public string MedicamentName { get; set; } = string.Empty;

    public string Exec { get; set; } = string.Empty;
    public string MedText { get; set; } = string.Empty;
}