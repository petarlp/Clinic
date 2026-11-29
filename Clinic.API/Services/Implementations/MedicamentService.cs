using Clinic.API.Data;
using Clinic.API.Models.DTOs.Medicaments;
using Clinic.API.Models.Entities;
using Clinic.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinic.API.Services.Implementations;

public class MedicamentService : IMedicamentService
{
    private readonly ApplicationDbContext _context;

    public MedicamentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MedicamentResponse>> GetAllAsync()
    {
        return await _context.Medicaments
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .Select(m => new MedicamentResponse
            {
                Id = m.Id,
                Name = m.Name
            })
            .ToListAsync();
    }

    public async Task<MedicamentResponse?> GetByIdAsync(int id)
    {
        return await _context.Medicaments
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MedicamentResponse
            {
                Id = m.Id,
                Name = m.Name
            })
            .FirstOrDefaultAsync();
    }

    public async Task<MedicamentResponse> CreateAsync(
        CreateMedicamentRequest request)
    {
        var medicament = new Medicament
        {
            Name = request.Name.Trim()
        };

        _context.Medicaments.Add(medicament);
        await _context.SaveChangesAsync();

        return new MedicamentResponse
        {
            Id = medicament.Id,
            Name = medicament.Name
        };
    }

    public async Task<MedicamentResponse?> UpdateAsync(
        int id,
        UpdateMedicamentRequest request)
    {
        var medicament = await _context.Medicaments.FindAsync(id);

        if (medicament == null)
            return null;

        medicament.Name = request.Name.Trim();

        await _context.SaveChangesAsync();

        return new MedicamentResponse
        {
            Id = medicament.Id,
            Name = medicament.Name
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var medicament = await _context.Medicaments.FindAsync(id);

        if (medicament == null)
            return false;

        _context.Medicaments.Remove(medicament);
        await _context.SaveChangesAsync();

        return true;
    }
}

