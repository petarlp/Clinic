using Clinic.API.Models.DTOs.AmbulatoryLists;

namespace Clinic.API.Services.Interfaces;

public interface IAmbulatoryListService
{
    Task<List<AmbulatoryListResponse>> GetAllAsync(
        string ownerId, bool isAdmin);

    Task<AmbulatoryListResponse?> GetByIdAsync(
        int id, string ownerId, bool isAdmin);

    Task<AmbulatoryListResponse?> CreateAsync(
        CreateAmbulatoryListRequest request, string ownerId);

    Task<AmbulatoryListResponse?> UpdateAsync(
        int id, UpdateAmbulatoryListRequest request, string ownerId);

    Task<bool> DeleteAsync(
        int id, string ownerId, bool isAdmin);

    Task<int> GetCountAsync(
        string ownerId, bool isAdmin);
}
