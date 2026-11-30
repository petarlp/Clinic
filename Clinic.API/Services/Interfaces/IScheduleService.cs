using Clinic.API.Models.DTOs.Schedules;

namespace Clinic.API.Services.Interfaces;

public interface IScheduleService
{
    Task<List<ScheduleResponse>> GetAllAsync(string ownerId);
    Task<ScheduleResponse?> GetByIdAsync(int id, string ownerId);
    Task<ScheduleResponse?> CreateAsync(CreateScheduleRequest request, string ownerId);
    Task<ScheduleResponse?> UpdateAsync(int id, UpdateScheduleRequest request, string ownerId);
    Task<bool> DeleteAsync(int id, string ownerId);
    Task<int> GetCountAsync(string ownerId);
}
