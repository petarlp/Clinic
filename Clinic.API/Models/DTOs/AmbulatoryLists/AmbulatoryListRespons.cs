
namespace Clinic.API.Models.DTOs.AmbulatoryLists;

public class AmbulatoryListResponse
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;

    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;

    public int MkbId { get; set; }
    public string MkbCode { get; set; } = string.Empty;
    public string MkbText { get; set; } = string.Empty;

    public string MainDiagnose { get; set; } = string.Empty;
    public string MedHistory { get; set; } = string.Empty;
    public string ObjState { get; set; } = string.Empty;
    public string MedResearch { get; set; } = string.Empty;
    public string Teraphy { get; set; } = string.Empty;
}

