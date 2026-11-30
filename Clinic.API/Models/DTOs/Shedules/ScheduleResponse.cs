namespace Clinic.API.Models.DTOs.Schedules;

public class ScheduleResponse
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;

    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
