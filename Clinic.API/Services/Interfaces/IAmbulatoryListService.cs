
using Clinic.API.Models.DTOs.AmbulatoryLists;

namespace Clinic.API.Services.Interfaces;

public interface IAmbulatoryListService
{
    Task<List<AmbulatoryListResponse>> GetAllAsync(string ownerId);

    Task<AmbulatoryListResponse?> GetByIdAsync(int id, string ownerId);

    Task<AmbulatoryListResponse?> CreateAsync(
        CreateAmbulatoryListRequest request, string ownerId);

    Task<AmbulatoryListResponse?> UpdateAsync(
        int id, UpdateAmbulatoryListRequest request, string ownerId);

    Task<bool> DeleteAsync(int id, string ownerId);

    Task<int> GetCountAsync(string ownerId);

}
