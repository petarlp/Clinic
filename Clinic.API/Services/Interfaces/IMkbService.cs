using Clinic.API.Models.DTOs.Mkbs;

namespace Clinic.API.Services.Interfaces;

public interface IMkbService
{
    Task<List<MkbResponse>> GetAllAsync();

    Task<PagedMkbResponse> GetPagedAsync(
        int page,
        int pageSize,
        string? search);

    Task<MkbResponse?> GetByIdAsync(int id, string ownerId);

    Task<MkbResponse> CreateAsync(CreateMkbRequest request, string ownerId);

    Task<MkbResponse?> UpdateAsync(
        int id,
        UpdateMkbRequest request,
        string ownerId);

    Task<bool> DeleteAsync(int id, string ownerId);
}