
using Clinic.API.Data;
using Clinic.API.Models;
using Clinic.API.Models.DTOs.Schedules;
using Clinic.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinic.API.Services.Implementations;

public class ScheduleService : IScheduleService
{
    private readonly ApplicationDbContext _context;

    public ScheduleService(ApplicationDbContext context)
    {
        _context = context;
    }

    private IQueryable<Schedule> GetQuery(string ownerId)
    {
        return _context.Schedules
            .AsNoTracking()
            .Where(s => s.OwnerId == ownerId)
            .Include(s => s.Patient)
            .Include(s => s.Doctor);
    }

    private static ScheduleResponse Map(Schedule schedule)
    {
        return new ScheduleResponse
        {
            Id = schedule.Id,
            Date = schedule.Date,
            PatientId = schedule.PatientId,
            PatientName = schedule.Patient.Name,
            DoctorId = schedule.DoctorId,
            DoctorName = schedule.Doctor.Name,
            Notes = schedule.Notes
        };
    }

    public async Task<List<ScheduleResponse>> GetAllAsync(string ownerId)
    {
        var schedules = await GetQuery(ownerId)
            .OrderBy(s => s.Date)
            .ToListAsync();

        return schedules.Select(Map).ToList();
    }

    public async Task<ScheduleResponse?> GetByIdAsync(int id, string ownerId)
    {
        var schedule = await GetQuery(ownerId)
            .FirstOrDefaultAsync(s => s.Id == id);

        return schedule == null ? null : Map(schedule);
    }

    public async Task<ScheduleResponse?> CreateAsync(
        CreateScheduleRequest request, string ownerId)
    {
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.OwnerId == ownerId);

        if (doctor == null)
            return null;

        var patientExists = await _context.Patients
            .AnyAsync(p => p.Id == request.PatientId && p.OwnerId == ownerId);

        if (!patientExists)
            return null;

        var schedule = new Schedule
        {
            Date = request.Date,
            PatientId = request.PatientId,
            DoctorId = doctor.Id,
            Notes = request.Notes?.Trim(),
            OwnerId = ownerId
        };

        _context.Schedules.Add(schedule);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(schedule.Id, ownerId);
    }

    public async Task<ScheduleResponse?> UpdateAsync(
        int id, UpdateScheduleRequest request, string ownerId)
    {
        var schedule = await _context.Schedules
            .FirstOrDefaultAsync(s => s.Id == id && s.OwnerId == ownerId);

        if (schedule == null)
            return null;

        var patientExists = await _context.Patients
            .AnyAsync(p => p.Id == request.PatientId && p.OwnerId == ownerId);

        if (!patientExists)
            return null;

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.OwnerId == ownerId);

        if (doctor == null)
            return null;

        schedule.Date = request.Date;
        schedule.PatientId = request.PatientId;
        schedule.DoctorId = doctor.Id;
        schedule.Notes = request.Notes?.Trim();

        await _context.SaveChangesAsync();

        return await GetByIdAsync(id, ownerId);
    }

    public async Task<bool> DeleteAsync(int id, string ownerId)
    {
        var schedule = await _context.Schedules
            .FirstOrDefaultAsync(s => s.Id == id && s.OwnerId == ownerId);

        if (schedule == null)
            return false;

        _context.Schedules.Remove(schedule);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<int> GetCountAsync(string ownerId)
    {
        return await _context.Schedules
            .CountAsync(s => s.OwnerId == ownerId);
    }
}
