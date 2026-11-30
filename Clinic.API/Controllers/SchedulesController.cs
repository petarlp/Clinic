using System.Security.Claims;
using Clinic.API.Models.DTOs.Schedules;
using Clinic.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SchedulesController : ControllerBase
{
    private readonly IScheduleService _scheduleService;

    public SchedulesController(IScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    private string OwnerId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _scheduleService.GetAllAsync(OwnerId);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _scheduleService.GetByIdAsync(id, OwnerId);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("count")]
    public async Task<IActionResult> GetCount()
    {
        var count = await _scheduleService.GetCountAsync(OwnerId);
        return Ok(count);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateScheduleRequest request)
    {
        var result = await _scheduleService.CreateAsync(request, OwnerId);

        if (result == null)
            return BadRequest("Невалиден пациент или лекар.");

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result
        );
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateScheduleRequest request)
    {
        var result = await _scheduleService.UpdateAsync(id, request, OwnerId);

        if (result == null)
            return NotFound("Графикът не е намерен или пациентът/лекарят са невалидни.");

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _scheduleService.DeleteAsync(id, OwnerId);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
