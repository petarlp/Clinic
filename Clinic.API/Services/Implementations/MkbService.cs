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

    public async Task<List<MkbResponse>> GetAllAsync(string ownerId)
    {
        return await _context.Mkbs
            .Where(m => m.OwnerId == ownerId)
            .OrderBy(m => m.Code)
            .Select(m => new MkbResponse
            {
                Id = m.Id,
                Code = m.Code,
                Text = m.Text
            })
            .ToListAsync();
    }

    public async Task<MkbResponse?> GetByIdAsync(int id, string ownerId)
    {
        return await _context.Mkbs
            .Where(m => m.Id == id && m.OwnerId == ownerId)
            .Select(m => new MkbResponse
            {
                Id = m.Id,
                Code = m.Code,
                Text = m.Text
            })
            .FirstOrDefaultAsync();
    }

    public async Task<MkbResponse> CreateAsync(CreateMkbRequest request, string ownerId)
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

    public async Task<MkbResponse?> UpdateAsync(int id, UpdateMkbRequest request, string ownerId)
    {
        var mkb = await _context.Mkbs
            .FirstOrDefaultAsync(m => m.Id == id && m.OwnerId == ownerId);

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

    public async Task<bool> DeleteAsync(int id, string ownerId)
    {
        var mkb = await _context.Mkbs
            .FirstOrDefaultAsync(m => m.Id == id && m.OwnerId == ownerId);

        if (mkb == null)
            return false;

        _context.Mkbs.Remove(mkb);
        await _context.SaveChangesAsync();

        return true;
    }
}