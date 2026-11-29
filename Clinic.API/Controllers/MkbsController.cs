
using System.Security.Claims;
using Clinic.API.Models.DTOs.Mkbs;
using Clinic.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MkbsController : ControllerBase
{
    private readonly IMkbService _mkbService;

    public MkbsController(IMkbService mkbService)
    {
        _mkbService = mkbService;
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

        var result = await _mkbService.GetAllAsync(ownerId);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _mkbService.GetByIdAsync(id, ownerId);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMkbRequest request)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _mkbService.CreateAsync(request, ownerId);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateMkbRequest request)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var result = await _mkbService.UpdateAsync(id, request, ownerId);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var deleted = await _mkbService.DeleteAsync(id, ownerId);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
