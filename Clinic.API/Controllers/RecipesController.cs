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

    private string GetOwnerId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var recipes = await _recipeService.GetAllAsync(GetOwnerId());
        return Ok(recipes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var recipe = await _recipeService.GetByIdAsync(id, GetOwnerId());

        if (recipe == null)
            return NotFound();

        return Ok(recipe);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateRecipeRequest request)
    {
        var recipe = await _recipeService.CreateAsync(request, GetOwnerId());

        if (recipe == null)
            return BadRequest(new { message = "Невалиден пациент, лекар или медикамент." });

        return CreatedAtAction(nameof(GetById), new { id = recipe.Id }, recipe);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateRecipeRequest request)
    {
        var recipe = await _recipeService.UpdateAsync(id, request, GetOwnerId());

        if (recipe == null)
            return NotFound(new { message = "Рецептата не е намерена или има невалидни данни." });

        return Ok(recipe);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _recipeService.DeleteAsync(id, GetOwnerId());

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
