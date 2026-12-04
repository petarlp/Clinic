using Clinic.API.Models.DTOs.Recipes;

namespace Clinic.API.Services.Interfaces;

public interface IRecipeService
{
    Task<List<RecipeResponse>> GetAllAsync(
        string ownerId,
        bool isAdmin);

    Task<RecipeResponse?> GetByIdAsync(
        int id,
        string ownerId,
        bool isAdmin);

    Task<RecipeResponse?> CreateAsync(
        CreateRecipeRequest request,
        string ownerId);

    Task<RecipeResponse?> UpdateAsync(
        int id,
        UpdateRecipeRequest request,
        string ownerId);

    Task<bool> DeleteAsync(
        int id,
        string ownerId,
        bool isAdmin);
}
