
using Clinic.API.Data;
using Clinic.API.Models.DTOs.Mkbs;
using Clinic.API.Models.Entities;
using Clinic.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinic.API.Services.Implementations;

public class MkbService : IMkbService
{
    private readonly ApplicationDbContext _context;

    public MkbService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Всички потребители виждат всички МКБ
    public async Task<List<MkbResponse>> GetAllAsync()
    {
        return await _context.Mkbs
            .OrderBy(m => m.Code)
            .Select(m => new MkbResponse
            {
                Id = m.Id,
                Code = m.Code,
                Text = m.Text
            })
            .ToListAsync();
    }

    // Всички потребители могат да преглеждат всеки МКБ запис
    public async Task<MkbResponse?> GetByIdAsync(int id, string ownerId)
    {
        return await _context.Mkbs
            .Select(m => new MkbResponse
            {
                Id = m.Id,
                Code = m.Code,
                Text = m.Text
            })
            .FirstOrDefaultAsync();
    }

    // Всеки потребител може да добавя МКБ
    public async Task<MkbResponse> CreateAsync(
        CreateMkbRequest request,
        string ownerId)
    {
        var mkb = new Mkb
        {
            Code = request.Code.Trim(),
            Text = request.Text.Trim(),
            OwnerId = ownerId
        };

        _context.Mkbs.Add(mkb);
        await _context.SaveChangesAsync();

        return new MkbResponse
        {
            Id = mkb.Id,
            Code = mkb.Code,
            Text = mkb.Text
        };
    }

    // Редактиране само от създателя
    public async Task<MkbResponse?> UpdateAsync(
        int id,
        UpdateMkbRequest request,
        string ownerId)
    {
        var mkb = await _context.Mkbs
            .FirstOrDefaultAsync(m =>
                m.Id == id);

        if (mkb == null)
            return null;

        mkb.Code = request.Code.Trim();
        mkb.Text = request.Text.Trim();

        await _context.SaveChangesAsync();

        return new MkbResponse
        {
            Id = mkb.Id,
            Code = mkb.Code,
            Text = mkb.Text
        };
    }

    // Изтриване само от създателя
    public async Task<bool> DeleteAsync(int id, string ownerId)
    {
        var mkb = await _context.Mkbs
            .FirstOrDefaultAsync(m =>
                m.Id == id);

        if (mkb == null)
            return false;

        _context.Mkbs.Remove(mkb);
        await _context.SaveChangesAsync();

        return true;
    }
}
