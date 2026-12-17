
using Clinic.API.Models.DTOs.Medicaments;
using Clinic.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic.API.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(
    AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme,
    Roles = "Administrator")]
public class MedicamentsViewController : Controller
{
    private readonly IMedicamentService _medicamentService;

    public MedicamentsViewController(
        IMedicamentService medicamentService)
    {
        _medicamentService = medicamentService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        const int pageSize = 10;

        var result = await _medicamentService.GetPagedAsync(
            page,
            pageSize,
            search);

        return View(result);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateMedicamentRequest());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateMedicamentRequest request)
    {
        if (!ModelState.IsValid)
            return View(request);

        try
        {
            await _medicamentService.CreateAsync(request);

            TempData["Success"] = "Медикаментът беше добавен успешно.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Възникна грешка при записването на медикамента.");

            return View(request);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var medicament = await _medicamentService.GetByIdAsync(id);

        if (medicament == null)
            return NotFound();

        ViewBag.Id = medicament.Id;

        var model = new UpdateMedicamentRequest
        {
            Name = medicament.Name
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        UpdateMedicamentRequest request)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Id = id;
            return View(request);
        }

        try
        {
            var result = await _medicamentService.UpdateAsync(id, request);

            if (result == null)
                return NotFound();

            TempData["Success"] = "Медикаментът беше редактиран успешно.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ViewBag.Id = id;

            ModelState.AddModelError(
                string.Empty,
                "Възникна грешка при редактирането.");

            return View(request);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var medicament = await _medicamentService.GetByIdAsync(id);

        if (medicament == null)
            return NotFound();

        return View(medicament);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var medicament = await _medicamentService.GetByIdAsync(id);

        if (medicament == null)
            return NotFound();

        var isUsed = await _medicamentService.IsUsedInRecipesAsync(id);

        if (isUsed)
        {
            TempData["Error"] =
                "Медикаментът не може да бъде изтрит, защото се използва в рецепти.";

            return RedirectToAction(nameof(Index));
        }

        try
        {
            var deleted = await _medicamentService.DeleteAsync(id);

            if (!deleted)
            {
                TempData["Error"] =
                    "Медикаментът не беше изтрит.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Медикаментът беше изтрит успешно.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "Медикаментът не може да бъде изтрит, защото е свързан с други записи.";
        }

        return RedirectToAction(nameof(Index));
    }
}
