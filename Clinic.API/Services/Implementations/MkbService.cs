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

    // Всички МКБ записи – запазваме метода за React API.
    public async Task<List<MkbResponse>> GetAllAsync()
    {
        return await _context.Mkbs
            .AsNoTracking()
            .OrderBy(m => m.Code)
            .Select(m => new MkbResponse
            {
                Id = m.Id,
                Code = m.Code,
                Text = m.Text
            })
            .ToListAsync();
    }

    // Сървърно странициране за MVC администрацията.
    public async Task<PagedMkbResponse> GetPagedAsync(
        int page,
        int pageSize,
        string? search)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Mkbs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            query = query.Where(m =>
                m.Code.ToLower().Contains(search.ToLower()) ||
                m.Text.ToLower().Contains(search.ToLower()));
        }

        var totalCount = await query.CountAsync();

        var totalPages = (int)Math.Ceiling(
            totalCount / (double)pageSize);

        // Ако страницата вече не съществува,
        // показваме последната налична страница.
        if (totalPages > 0 && page > totalPages)
        {
            page = totalPages;
        }

        var items = await query
            .OrderBy(m => m.Code)
            .ThenBy(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new MkbResponse
            {
                Id = m.Id,
                Code = m.Code,
                Text = m.Text
            })
            .ToListAsync();

        return new PagedMkbResponse
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            Search = search ?? string.Empty
        };
    }

    public async Task<MkbResponse?> GetByIdAsync(
        int id,
        string ownerId)
    {
        return await _context.Mkbs
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MkbResponse
            {
                Id = m.Id,
                Code = m.Code,
                Text = m.Text
            })
            .FirstOrDefaultAsync();
    }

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

    public async Task<MkbResponse?> UpdateAsync(
        int id,
        UpdateMkbRequest request,
        string ownerId)
    {
        var mkb = await _context.Mkbs
            .FirstOrDefaultAsync(m => m.Id == id);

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

    public async Task<bool> DeleteAsync(
        int id,
        string ownerId)
    {
        var mkb = await _context.Mkbs
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mkb == null)
            return false;

        _context.Mkbs.Remove(mkb);
        await _context.SaveChangesAsync();

        return true;
    }
}