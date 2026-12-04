
using System.Security.Claims;
using Clinic.API.Models.DTOs.Recipes;
using Clinic.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly IRecipeService _recipeService;

    public RecipesController(IRecipeService recipeService)
    {
        _recipeService = recipeService;
    }

    private string? GetOwnerId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private bool IsAdmin()
    {
        return User.IsInRole("Administrator");
    }

    // GET: api/Recipes
    // Лекарят вижда своите рецепти.
    // Администраторът вижда всички.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var recipes = await _recipeService.GetAllAsync(ownerId, IsAdmin());

        return Ok(recipes);
    }

    // GET: api/Recipes/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var recipe = await _recipeService.GetByIdAsync(
            id,
            ownerId,
            IsAdmin()
        );

        if (recipe == null)
            return NotFound();

        return Ok(recipe);
    }

    // POST: api/Recipes
    // Само лекар може да създава рецепти.
    // DoctorId се определя автоматично в Service.
    [HttpPost]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> Create(CreateRecipeRequest request)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var recipe = await _recipeService.CreateAsync(request, ownerId);

        if (recipe == null)
        {
            return BadRequest(new
            {
                message = "Не е намерен лекар за текущия потребител или избраните пациент и медикамент са невалидни."
            });
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = recipe.Id },
            recipe
        );
    }

    // PUT: api/Recipes/5
    // Само лекар може да редактира собствените си рецепти.
    [HttpPut("{id:int}")]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> Update(
        int id,
        UpdateRecipeRequest request)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var recipe = await _recipeService.UpdateAsync(
            id,
            request,
            ownerId
        );

        if (recipe == null)
        {
            return NotFound(new
            {
                message = "Рецептата не е намерена или избраните данни са невалидни."
            });
        }

        return Ok(recipe);
    }

    // DELETE: api/Recipes/5
    // Лекарят изтрива само собствените си рецепти.
    // Администраторът може да изтрие всяка рецепта.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var deleted = await _recipeService.DeleteAsync(
            id,
            ownerId,
            IsAdmin()
        );

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
