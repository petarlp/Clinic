
using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Models.Entities;

public class AmbulatoryList
{
    public int Id { get; set; }

    [Required]
    public DateTime Date { get; set; }

    // Връзка с пациент
    [Required]
    public int PatientId { get; set; }

    public Patient Patient { get; set; } = null!;

    // Връзка с лекар
    [Required]
    public int DoctorId { get; set; }

    public Doctor Doctor { get; set; } = null!;

    // Връзка с МКБ
    [Required]
    public int MkbId { get; set; }

    public Mkb Mkb { get; set; } = null!;

    [Required]
    [MaxLength(2000)]
    public string MainDiagnose { get; set; } = string.Empty;

    [Required]
    [MaxLength(4000)]
    public string MedHistory { get; set; } = string.Empty;

    [Required]
    [MaxLength(4000)]
    public string ObjState { get; set; } = string.Empty;

    [Required]
    [MaxLength(4000)]
    public string MedResearch { get; set; } = string.Empty;

    [Required]
    [MaxLength(4000)]
    public string Teraphy { get; set; } = string.Empty;

    // Собственик на амбулаторния лист
    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public ApplicationUser Owner { get; set; } = null!;
}

