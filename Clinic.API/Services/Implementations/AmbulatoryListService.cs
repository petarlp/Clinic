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

    private IQueryable<AmbulatoryList> GetQuery(string ownerId)
    {
        return _context.AmbulatoryLists
            .AsNoTracking()
            .Where(a => a.OwnerId == ownerId);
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

    public async Task<List<AmbulatoryListResponse>> GetAllAsync(string ownerId)
    {
        var records = await GetQuery(ownerId)
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Mkb)
            .OrderByDescending(a => a.Date)
            .ToListAsync();

        return records.Select(MapToResponse).ToList();
    }

    public async Task<AmbulatoryListResponse?> GetByIdAsync(int id, string ownerId)
    {
        var record = await GetQuery(ownerId)
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Mkb)
            .FirstOrDefaultAsync(a => a.Id == id);

        return record == null ? null : MapToResponse(record);
    }

    private async Task<bool> ReferencesBelongToOwnerAsync(
        int patientId, int doctorId, int mkbId, string ownerId)
    {
        var patientExists = await _context.Patients
            .AnyAsync(p => p.Id == patientId && p.OwnerId == ownerId);

        var doctorExists = await _context.Doctors
            .AnyAsync(d => d.Id == doctorId && d.OwnerId == ownerId);

        var mkbExists = await _context.Mkbs
            .AnyAsync(m => m.Id == mkbId && m.OwnerId == ownerId);

        return patientExists && doctorExists && mkbExists;
    }

    public async Task<AmbulatoryListResponse?> CreateAsync(
        CreateAmbulatoryListRequest request, string ownerId)
    {
        var validReferences = await ReferencesBelongToOwnerAsync(
            request.PatientId,
            request.DoctorId,
            request.MkbId,
            ownerId);

        if (!validReferences)
            return null;

        var record = new AmbulatoryList
        {
            Date = request.Date,
            PatientId = request.PatientId,
            DoctorId = request.DoctorId,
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

        return await GetByIdAsync(record.Id, ownerId);
    }

    public async Task<AmbulatoryListResponse?> UpdateAsync(
        int id, UpdateAmbulatoryListRequest request, string ownerId)
    {
        var record = await _context.AmbulatoryLists
            .FirstOrDefaultAsync(a => a.Id == id && a.OwnerId == ownerId);

        if (record == null)
            return null;

        var validReferences = await ReferencesBelongToOwnerAsync(
            request.PatientId,
            request.DoctorId,
            request.MkbId,
            ownerId);

        if (!validReferences)
            return null;

        record.Date = request.Date;
        record.PatientId = request.PatientId;
        record.DoctorId = request.DoctorId;
        record.MkbId = request.MkbId;
        record.MainDiagnose = request.MainDiagnose.Trim();
        record.MedHistory = request.MedHistory.Trim();
        record.ObjState = request.ObjState.Trim();
        record.MedResearch = request.MedResearch.Trim();
        record.Teraphy = request.Teraphy.Trim();

        await _context.SaveChangesAsync();

        return await GetByIdAsync(record.Id, ownerId);
    }

    public async Task<bool> DeleteAsync(int id, string ownerId)
    {
        var record = await _context.AmbulatoryLists
            .FirstOrDefaultAsync(a => a.Id == id && a.OwnerId == ownerId);

        if (record == null)
            return false;

        _context.AmbulatoryLists.Remove(record);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<int> GetCountAsync(string ownerId)
    {
        return await _context.AmbulatoryLists
            .CountAsync(x => x.OwnerId == ownerId);
    }
}
