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

    // Администраторът вижда всички рецепти.
    // Лекарят вижда само собствените си рецепти.
    private IQueryable<Recipe> GetQuery(string ownerId, bool isAdmin)
    {
        var query = _context.Recipes.AsQueryable();

        if (!isAdmin)
        {
            query = query.Where(r => r.OwnerId == ownerId);
        }

        return query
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

    // GET ALL
    public async Task<List<RecipeResponse>> GetAllAsync(
        string ownerId,
        bool isAdmin)
    {
        var recipes = await GetQuery(ownerId, isAdmin)
            .AsNoTracking()
            .OrderByDescending(r => r.Date)
            .ToListAsync();

        return recipes.Select(MapToResponse).ToList();
    }

    // GET BY ID
    public async Task<RecipeResponse?> GetByIdAsync(
        int id,
        string ownerId,
        bool isAdmin)
    {
        var recipe = await GetQuery(ownerId, isAdmin)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        return recipe == null ? null : MapToResponse(recipe);
    }

    // CREATE
    // DoctorId се определя автоматично от текущия потребител.
    public async Task<RecipeResponse?> CreateAsync(
        CreateRecipeRequest request,
        string ownerId)
    {
        // Намираме лекаря, свързан с текущия потребител.
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.OwnerId == ownerId);

        if (doctor == null)
            return null;

        // Проверяваме пациента.
        var patientExists = await _context.Patients
            .AnyAsync(p =>
                p.Id == request.PatientId &&
                p.OwnerId == ownerId);

        if (!patientExists)
            return null;

        // Проверяваме медикамента.
        var medicamentExists = await _context.Medicaments
            .AnyAsync(m => m.Id == request.MedicamentId);

        if (!medicamentExists)
            return null;

        var recipe = new Recipe
        {
            Date = request.Date,
            PatientId = request.PatientId,

            // Лекарят се задава автоматично.
            DoctorId = doctor.Id,

            MedicamentId = request.MedicamentId,

            Exec = request.Exec.Trim(),
            MedText = request.MedText.Trim(),

            OwnerId = ownerId
        };

        _context.Recipes.Add(recipe);

        await _context.SaveChangesAsync();

        return await GetByIdAsync(recipe.Id, ownerId, false);
    }

    // UPDATE
    // DoctorId не се променя при редакция.
    public async Task<RecipeResponse?> UpdateAsync(
        int id,
        UpdateRecipeRequest request,
        string ownerId)
    {
        // Лекарят може да редактира само собствените си рецепти.
        var recipe = await _context.Recipes
            .FirstOrDefaultAsync(r =>
                r.Id == id &&
                r.OwnerId == ownerId);

        if (recipe == null)
            return null;

        // Проверяваме пациента.
        var patientExists = await _context.Patients
            .AnyAsync(p =>
                p.Id == request.PatientId &&
                p.OwnerId == ownerId);

        if (!patientExists)
            return null;

        // Проверяваме медикамента.
        var medicamentExists = await _context.Medicaments
            .AnyAsync(m => m.Id == request.MedicamentId);

        if (!medicamentExists)
            return null;

        recipe.Date = request.Date;
        recipe.PatientId = request.PatientId;

        // DoctorId остава непроменен!

        recipe.MedicamentId = request.MedicamentId;
        recipe.Exec = request.Exec.Trim();
        recipe.MedText = request.MedText.Trim();

        await _context.SaveChangesAsync();

        return await GetByIdAsync(recipe.Id, ownerId, false);
    }

    // DELETE
    // Администраторът може да изтрие всяка рецепта.
    // Лекарят може да изтрие само собствените си рецепти.
    public async Task<bool> DeleteAsync(
        int id,
        string ownerId,
        bool isAdmin)
    {
        IQueryable<Recipe> query = _context.Recipes;

        if (!isAdmin)
        {
            query = query.Where(r => r.OwnerId == ownerId);
        }

        var recipe = await query.FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
            return false;

        _context.Recipes.Remove(recipe);

        await _context.SaveChangesAsync();

        return true;
    }
}
