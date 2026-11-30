
using System.ComponentModel.DataAnnotations;
using Clinic.API.Models.Entities;

namespace Clinic.API.Models;

public class Schedule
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

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [Required]
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser Owner { get; set; } = null!;
}
