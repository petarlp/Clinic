using Clinic.API.Data;
using Clinic.API.Models.DTOs.AmbulatoryLists;
using Clinic.API.Models.Entities;
using Clinic.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinic.API.Services.Implementations;

public class AmbulatoryListService : IAmbulatoryListService
{
    private readonly ApplicationDbContext _context;

    public AmbulatoryListService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Администраторът получава всички записи,
    // лекарят - само собствените.
    private IQueryable<AmbulatoryList> GetQuery(string ownerId, bool isAdmin)
    {
        var query = _context.AmbulatoryLists.AsNoTracking();

        if (!isAdmin)
        {
            query = query.Where(a => a.OwnerId == ownerId);
        }

        return query;
    }

    private static AmbulatoryListResponse MapToResponse(AmbulatoryList a)
    {
        return new AmbulatoryListResponse
        {
            Id = a.Id,
            Date = a.Date,

            PatientId = a.PatientId,
            PatientName = a.Patient.Name,

            DoctorId = a.DoctorId,
            DoctorName = a.Doctor.Name,

            MkbId = a.MkbId,
            MkbCode = a.Mkb.Code,
            MkbText = a.Mkb.Text,

            MainDiagnose = a.MainDiagnose,
            MedHistory = a.MedHistory,
            ObjState = a.ObjState,
            MedResearch = a.MedResearch,
            Teraphy = a.Teraphy
        };
    }

    // GET ALL
    public async Task<List<AmbulatoryListResponse>> GetAllAsync(
        string ownerId,
        bool isAdmin)
    {
        var records = await GetQuery(ownerId, isAdmin)
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Mkb)
            .OrderByDescending(a => a.Date)
            .ToListAsync();

        return records.Select(MapToResponse).ToList();
    }

    // GET BY ID
    public async Task<AmbulatoryListResponse?> GetByIdAsync(
        int id,
        string ownerId,
        bool isAdmin)
    {
        var record = await GetQuery(ownerId, isAdmin)
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Mkb)
            .FirstOrDefaultAsync(a => a.Id == id);

        return record == null ? null : MapToResponse(record);
    }

    // CREATE
    // DoctorId се определя автоматично от текущия потребител.
    public async Task<AmbulatoryListResponse?> CreateAsync(
        CreateAmbulatoryListRequest request,
        string ownerId)
    {
        // Намираме лекаря, свързан с текущия потребител.
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.OwnerId == ownerId);

        if (doctor == null)
        {
            return null;
        }

        // Проверяваме дали пациентът принадлежи на текущия потребител.
        var patientExists = await _context.Patients
            .AnyAsync(p =>
                p.Id == request.PatientId &&
                p.OwnerId == ownerId);

        if (!patientExists)
        {
            return null;
        }

        // Проверяваме дали МКБ записът съществува.
        // Тук проверката е само по Id, защото МКБ може да е общ запис,
        // видим за повече от един потребител.
        var mkbExists = await _context.Mkbs
            .AnyAsync(m => m.Id == request.MkbId);

        if (!mkbExists)
        {
            return null;
        }

        var record = new AmbulatoryList
        {
            Date = request.Date,
            PatientId = request.PatientId,

            // Не използваме DoctorId от заявката!
            DoctorId = doctor.Id,

            MkbId = request.MkbId,

            MainDiagnose = request.MainDiagnose.Trim(),
            MedHistory = request.MedHistory.Trim(),
            ObjState = request.ObjState.Trim(),
            MedResearch = request.MedResearch.Trim(),
            Teraphy = request.Teraphy.Trim(),

            OwnerId = ownerId
        };

        _context.AmbulatoryLists.Add(record);

        await _context.SaveChangesAsync();

        return await GetByIdAsync(record.Id, ownerId, false);
    }

    // UPDATE
    // DoctorId не се променя при редакция.
    public async Task<AmbulatoryListResponse?> UpdateAsync(
        int id,
        UpdateAmbulatoryListRequest request,
        string ownerId)
    {
        // Лекарят може да редактира само собствените си записи.
        var record = await _context.AmbulatoryLists
            .FirstOrDefaultAsync(a =>
                a.Id == id &&
                a.OwnerId == ownerId);

        if (record == null)
        {
            return null;
        }

        var patientExists = await _context.Patients
            .AnyAsync(p =>
                p.Id == request.PatientId &&
                p.OwnerId == ownerId);

        if (!patientExists)
        {
            return null;
        }

        var mkbExists = await _context.Mkbs
            .AnyAsync(m => m.Id == request.MkbId);

        if (!mkbExists)
        {
            return null;
        }

        record.Date = request.Date;
        record.PatientId = request.PatientId;

        // DoctorId остава непроменен!

        record.MkbId = request.MkbId;
        record.MainDiagnose = request.MainDiagnose.Trim();
        record.MedHistory = request.MedHistory.Trim();
        record.ObjState = request.ObjState.Trim();
        record.MedResearch = request.MedResearch.Trim();
        record.Teraphy = request.Teraphy.Trim();

        await _context.SaveChangesAsync();

        return await GetByIdAsync(record.Id, ownerId, false);
    }

    // DELETE
    // Администраторът може да изтрие всеки запис.
    // Лекарят може да изтрие само собствените си записи.
    public async Task<bool> DeleteAsync(
        int id,
        string ownerId,
        bool isAdmin)
    {
        IQueryable<AmbulatoryList> query = _context.AmbulatoryLists;

        if (!isAdmin)
        {
            query = query.Where(a => a.OwnerId == ownerId);
        }

        var record = await query.FirstOrDefaultAsync(a => a.Id == id);

        if (record == null)
        {
            return false;
        }

        _context.AmbulatoryLists.Remove(record);

        await _context.SaveChangesAsync();

        return true;
    }

    // COUNT
    public async Task<int> GetCountAsync(
        string ownerId,
        bool isAdmin)
    {
        return await GetQuery(ownerId, isAdmin).CountAsync();
    }
}
