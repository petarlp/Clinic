using System.Security.Claims;
using Clinic.API.Models.DTOs.AmbulatoryLists;
using Clinic.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AmbulatoryListsController : ControllerBase
{
    private readonly IAmbulatoryListService _service;

    public AmbulatoryListsController(IAmbulatoryListService service)
    {
        _service = service;
    }

    private string? GetOwnerId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _service.GetAllAsync(ownerId);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _service.GetByIdAsync(id, ownerId);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateAmbulatoryListRequest request)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _service.CreateAsync(request, ownerId);

        if (result == null)
            return BadRequest(new
            {
                message = "Избраният пациент, лекар или МКБ запис не съществува или не принадлежи на текущия потребител."
            });

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateAmbulatoryListRequest request)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _service.UpdateAsync(id, request, ownerId);

        if (result == null)
            return BadRequest(new
            {
                message = "Записът не съществува или избраните свързани записи са невалидни."
            });

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var deleted = await _service.DeleteAsync(id, ownerId);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    [HttpGet("count")]
    public async Task<IActionResult> GetCount()
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var count = await _service.GetCountAsync(ownerId);

        return Ok(count);
    }


}

