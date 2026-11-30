using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Models.DTOs.Schedules;

public class UpdateScheduleRequest
{
    [Required]
    public DateTime Date { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }
}
