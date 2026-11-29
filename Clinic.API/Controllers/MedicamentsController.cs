using Clinic.API.Models.DTOs.Medicaments;
using Clinic.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.API.Controllers;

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

    [HttpPost]
    public async Task<ActionResult<MedicamentResponse>> Create(
        CreateMedicamentRequest request)
    {
        var medicament = await _medicamentService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = medicament.Id },
            medicament);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MedicamentResponse>> Update(
        int id,
        UpdateMedicamentRequest request)
    {
        var medicament = await _medicamentService.UpdateAsync(id, request);

        if (medicament == null)
            return NotFound();

        return Ok(medicament);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _medicamentService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            return Conflict(new
            {
                message = "Лекарството вече се използва в рецепти и не може да бъде изтрито."
            });
        }
    }
}
