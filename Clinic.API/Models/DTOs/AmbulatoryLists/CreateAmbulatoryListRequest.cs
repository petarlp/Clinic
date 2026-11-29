
using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Models.DTOs.AmbulatoryLists;

public class CreateAmbulatoryListRequest
{
    [Required]
    public DateTime Date { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    [Required]
    public int MkbId { get; set; }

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
}

