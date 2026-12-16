
using Clinic.API.Models.DTOs.Medicaments;
using Clinic.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic.API.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MedicamentsController : ControllerBase
{
    private readonly IMedicamentService _medicamentService;

    public MedicamentsController(IMedicamentService medicamentService)
    {
        _medicamentService = medicamentService;
    }

    // Всички автентикирани потребители могат да преглеждат.
    [HttpGet]
    public async Task<ActionResult<List<MedicamentResponse>>> GetAll()
    {
        return Ok(await _medicamentService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MedicamentResponse>> GetById(int id)
    {
        var medicament = await _medicamentService.GetByIdAsync(id);

        if (medicament == null)
            return NotFound();

        return Ok(medicament);
    }

    // Само Administrator може да добавя.
    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<MedicamentResponse>> Create(
        CreateMedicamentRequest request)
    {
        var medicament = await _medicamentService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = medicament.Id },
            medicament);
    }

    // Само Administrator може да редактира.
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<MedicamentResponse>> Update(
        int id,
        UpdateMedicamentRequest request)
    {
        var medicament = await _medicamentService.UpdateAsync(id, request);

        if (medicament == null)
            return NotFound();

        return Ok(medicament);
    }

    // Само Administrator може да изтрива.
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _medicamentService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = "Лекарството вече се използва в рецепти и не може да бъде изтрито."
            });
        }
    }
}
