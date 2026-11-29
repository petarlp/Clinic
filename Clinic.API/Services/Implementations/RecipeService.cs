using Clinic.API.Data;
using Clinic.API.Models.DTOs.Recipes;
using Clinic.API.Models.Entities;
using Clinic.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinic.API.Services.Implementations;

public class RecipeService : IRecipeService
{
    private readonly ApplicationDbContext _context;

    public RecipeService(ApplicationDbContext context)
    {
        _context = context;
    }

    private IQueryable<Recipe> GetQuery(string ownerId)
    {
        return _context.Recipes
            .Where(r => r.OwnerId == ownerId)
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .Include(r => r.Medicament);
    }

    private static RecipeResponse MapToResponse(Recipe recipe)
    {
        return new RecipeResponse
        {
            Id = recipe.Id,
            Date = recipe.Date,
            PatientId = recipe.PatientId,
            PatientName = recipe.Patient.Name,
            DoctorId = recipe.DoctorId,
            DoctorName = recipe.Doctor.Name,
            MedicamentId = recipe.MedicamentId,
            MedicamentName = recipe.Medicament.Name,
            Exec = recipe.Exec,
            MedText = recipe.MedText
        };
    }

    private async Task<bool> ReferencesBelongToOwnerAsync(
        int patientId,
        int doctorId,
        int medicamentId,
        string ownerId)
    {
        var patientExists = await _context.Patients
            .AnyAsync(p => p.Id == patientId && p.OwnerId == ownerId);

        var doctorExists = await _context.Doctors
            .AnyAsync(d => d.Id == doctorId && d.OwnerId == ownerId);

        var medicamentExists = await _context.Medicaments
            .AnyAsync(m => m.Id == medicamentId);

        return patientExists && doctorExists && medicamentExists;
    }

    public async Task<List<RecipeResponse>> GetAllAsync(string ownerId)
    {
        var recipes = await GetQuery(ownerId)
            .AsNoTracking()
            .OrderByDescending(r => r.Date)
            .ToListAsync();

        return recipes.Select(MapToResponse).ToList();
    }

    public async Task<RecipeResponse?> GetByIdAsync(int id, string ownerId)
    {
        var recipe = await GetQuery(ownerId)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        return recipe == null ? null : MapToResponse(recipe);
    }

    public async Task<RecipeResponse?> CreateAsync(
        CreateRecipeRequest request,
        string ownerId)
    {
        var referencesValid = await ReferencesBelongToOwnerAsync(
            request.PatientId,
            request.DoctorId,
            request.MedicamentId,
            ownerId);

        if (!referencesValid)
            return null;

        var recipe = new Recipe
        {
            Date = request.Date,
            PatientId = request.PatientId,
            DoctorId = request.DoctorId,
            MedicamentId = request.MedicamentId,
            Exec = request.Exec.Trim(),
            MedText = request.MedText.Trim(),
            OwnerId = ownerId
        };

        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(recipe.Id, ownerId);
    }

    public async Task<RecipeResponse?> UpdateAsync(
        int id,
        UpdateRecipeRequest request,
        string ownerId)
    {
        var recipe = await _context.Recipes
            .FirstOrDefaultAsync(r => r.Id == id && r.OwnerId == ownerId);

        if (recipe == null)
            return null;

        var referencesValid = await ReferencesBelongToOwnerAsync(
            request.PatientId,
            request.DoctorId,
            request.MedicamentId,
            ownerId);

        if (!referencesValid)
            return null;

        recipe.Date = request.Date;
        recipe.PatientId = request.PatientId;
        recipe.DoctorId = request.DoctorId;
        recipe.MedicamentId = request.MedicamentId;
        recipe.Exec = request.Exec.Trim();
        recipe.MedText = request.MedText.Trim();

        await _context.SaveChangesAsync();

        return await GetByIdAsync(id, ownerId);
    }

    public async Task<bool> DeleteAsync(int id, string ownerId)
    {
        var recipe = await _context.Recipes
            .FirstOrDefaultAsync(r => r.Id == id && r.OwnerId == ownerId);

        if (recipe == null)
            return false;

        _context.Recipes.Remove(recipe);
        await _context.SaveChangesAsync();

        return true;
    }
}

