
using Clinic.API.Models.DTOs.Medicaments;

namespace Clinic.API.Services.Interfaces;

public interface IMedicamentService
{
    Task<List<MedicamentResponse>> GetAllAsync();

    Task<PagedMedicamentResponse> GetPagedAsync(
        int page,
        int pageSize,
        string? search);

    Task<MedicamentResponse?> GetByIdAsync(int id);

    Task<MedicamentResponse> CreateAsync(
        CreateMedicamentRequest request);

    Task<MedicamentResponse?> UpdateAsync(
        int id,
        UpdateMedicamentRequest request);

    Task<bool> IsUsedInRecipesAsync(int id);

    Task<bool> DeleteAsync(int id);
}
