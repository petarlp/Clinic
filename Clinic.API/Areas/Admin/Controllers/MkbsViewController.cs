
using System.Security.Claims;
using Clinic.API.Models.DTOs.Mkbs;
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
public class MkbsViewController : Controller
{
    private readonly IMkbService _mkbService;

    public MkbsViewController(IMkbService mkbService)
    {
        _mkbService = mkbService;
    }

    private string? GetOwnerId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    [HttpGet]
    public async Task<IActionResult> Index(
    int page = 1,
    string? search = null)
    {
        const int pageSize = 10;

        var result = await _mkbService.GetPagedAsync(
            page,
            pageSize,
            search);

        return View(result);
    }

    // GET: /Admin/MkbsView/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateMkbRequest());
    }

    // POST: /Admin/MkbsView/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMkbRequest model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        try
        {
            await _mkbService.CreateAsync(model, ownerId);

            TempData["Success"] = "МКБ кодът беше добавен успешно.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                "",
                "Неуспешно добавяне на МКБ код. Проверете данните.");
            return View(model);
        }
    }

    // GET: /Admin/MkbsView/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var mkb = await _mkbService.GetByIdAsync(id, ownerId);

        if (mkb == null)
            return NotFound();

        var model = new UpdateMkbRequest
        {
            Code = mkb.Code,
            Text = mkb.Text
        };

        ViewBag.Id = mkb.Id;

        return View(model);
    }

    // POST: /Admin/MkbsView/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        UpdateMkbRequest model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Id = id;
            return View(model);
        }

        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        try
        {
            var result = await _mkbService.UpdateAsync(id, model, ownerId);

            if (result == null)
                return NotFound();

            TempData["Success"] = "МКБ кодът беше редактиран успешно.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ViewBag.Id = id;
            ModelState.AddModelError(
                "",
                "Неуспешно редактиране на МКБ код.");

            return View(model);
        }
    }

    // GET: /Admin/MkbsView/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        var mkb = await _mkbService.GetByIdAsync(id, ownerId);

        if (mkb == null)
            return NotFound();

        return View(mkb);
    }

    // POST: /Admin/MkbsView/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ownerId = GetOwnerId();

        if (ownerId == null)
            return Unauthorized();

        try
        {
            var deleted = await _mkbService.DeleteAsync(id, ownerId);

            if (!deleted)
                return NotFound();

            TempData["Success"] = "МКБ кодът беше изтрит успешно.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "МКБ кодът не може да бъде изтрит, защото вероятно се използва в амбулаторни листове.";

            return RedirectToAction(nameof(Index));
        }
    }
}
