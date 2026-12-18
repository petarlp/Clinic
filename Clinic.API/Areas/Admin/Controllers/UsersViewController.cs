using Clinic.API.Areas.Admin.Models;
using Clinic.API.Data;
using Clinic.API.Models.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic.API.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(
    AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme,
    Roles = "Administrator")]
public class UsersViewController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _context;

    public UsersViewController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    // СПИСЪК
    [HttpGet("/Admin/Users")]
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .ToListAsync();

        var doctors = await _context.Doctors
            .AsNoTracking()
            .ToListAsync();

        var result = new List<AdminUserListItemViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var doctor = doctors.FirstOrDefault(
                d => d.OwnerId == user.Id);

            result.Add(new AdminUserListItemViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName ?? "",
                LastName = user.LastName ?? "",
                Email = user.Email ?? "",
                Role = roles.FirstOrDefault() ?? "",
                Uin = doctor?.Uin ?? "",
                CodSpec = doctor?.CodSpec ?? "",
                Address = doctor?.Address ?? ""
            });
        }

        return View(result);
    }

    // СЪЗДАВАНЕ - GET
    [HttpGet("/Admin/Users/Create")]
    public IActionResult Create()
    {
        return View(new AdminUserCreateViewModel());
    }

    // СЪЗДАВАНЕ - POST
    [HttpPost("/Admin/Users/Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        AdminUserCreateViewModel model)
    {
        ValidateRole(model.Role);

        if (model.Role == "User")
        {
            ValidateDoctorData(
                model.Uin,
                model.CodSpec,
                model.Address);
        }

        if (!ModelState.IsValid)
            return View(model);

        if (!await _roleManager.RoleExistsAsync(model.Role))
        {
            ModelState.AddModelError(
                nameof(model.Role),
                "Избраната роля не съществува.");

            return View(model);
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim()
        };

        var createResult = await _userManager.CreateAsync(
            user,
            model.Password);

        if (!createResult.Succeeded)
        {
            await transaction.RollbackAsync();
            AddIdentityErrors(createResult);
            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            model.Role);

        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync();
            AddIdentityErrors(roleResult);
            return View(model);
        }

        if (model.Role == "User")
        {
            var doctor = new Doctor
            {
                Name = $"{model.FirstName.Trim()} {model.LastName.Trim()}",
                Uin = model.Uin.Trim(),
                CodSpec = model.CodSpec.Trim(),
                Address = model.Address.Trim(),
                OwnerId = user.Id
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
        }

        await transaction.CommitAsync();

        TempData["Success"] = "Потребителят е създаден успешно.";

        return RedirectToAction(nameof(Index));
    }

    // РЕДАКТИРАНЕ - GET
    [HttpGet("/Admin/Users/Edit/{id}")]
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        var roles = await _userManager.GetRolesAsync(user);

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.OwnerId == user.Id);

        var model = new AdminUserEditViewModel
        {
            Id = user.Id,
            FirstName = user.FirstName ?? "",
            LastName = user.LastName ?? "",
            Email = user.Email ?? "",
            Role = roles.FirstOrDefault() ?? "User",
            Uin = doctor?.Uin ?? "",
            CodSpec = doctor?.CodSpec ?? "",
            Address = doctor?.Address ?? ""
        };

        return View(model);
    }

    // РЕДАКТИРАНЕ - POST
    [HttpPost("/Admin/Users/Edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        string id,
        AdminUserEditViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        ValidateRole(model.Role);

        if (model.Role == "User")
        {
            ValidateDoctorData(
                model.Uin,
                model.CodSpec,
                model.Address);
        }

        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        if (!await _roleManager.RoleExistsAsync(model.Role))
        {
            ModelState.AddModelError(
                nameof(model.Role),
                "Избраната роля не съществува.");

            return View(model);
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        var currentRole = currentRoles.FirstOrDefault();

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.OwnerId == user.Id);

        // При преминаване от User към Administrator
        // проверяваме дали лекарят се използва в документи.
        if (currentRole == "User" &&
            model.Role == "Administrator" &&
            doctor != null)
        {
            if (await DoctorIsUsedAsync(doctor.Id))
            {
                ModelState.AddModelError(
                    "",
                    "Потребителят не може да стане администратор, защото лекарският му профил участва в съществуващи документи.");

                return View(model);
            }
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        user.FirstName = model.FirstName.Trim();
        user.LastName = model.LastName.Trim();

        var emailResult = await _userManager.SetEmailAsync(
            user,
            model.Email.Trim());

        if (!emailResult.Succeeded)
        {
            await transaction.RollbackAsync();
            AddIdentityErrors(emailResult);
            return View(model);
        }

        var usernameResult = await _userManager.SetUserNameAsync(
            user,
            model.Email.Trim());

        if (!usernameResult.Succeeded)
        {
            await transaction.RollbackAsync();
            AddIdentityErrors(usernameResult);
            return View(model);
        }

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            await transaction.RollbackAsync();
            AddIdentityErrors(updateResult);
            return View(model);
        }

        // Смяна на ролята
        if (currentRole != model.Role)
        {
            if (currentRoles.Count > 0)
            {
                var removeRolesResult =
                    await _userManager.RemoveFromRolesAsync(
                        user,
                        currentRoles);

                if (!removeRolesResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    AddIdentityErrors(removeRolesResult);
                    return View(model);
                }
            }

            var addRoleResult = await _userManager.AddToRoleAsync(
                user,
                model.Role);

            if (!addRoleResult.Succeeded)
            {
                await transaction.RollbackAsync();
                AddIdentityErrors(addRoleResult);
                return View(model);
            }
        }

        // Потребителят е лекар
        if (model.Role == "User")
        {
            if (doctor == null)
            {
                doctor = new Doctor
                {
                    OwnerId = user.Id,
                    Name = $"{model.FirstName.Trim()} {model.LastName.Trim()}",
                    Uin = model.Uin.Trim(),
                    CodSpec = model.CodSpec.Trim(),
                    Address = model.Address.Trim()
                };

                _context.Doctors.Add(doctor);
            }
            else
            {
                doctor.Name =
                    $"{model.FirstName.Trim()} {model.LastName.Trim()}";

                doctor.Uin = model.Uin.Trim();
                doctor.CodSpec = model.CodSpec.Trim();
                doctor.Address = model.Address.Trim();
            }
        }
        // Потребителят става администратор
        else if (doctor != null)
        {
            _context.Doctors.Remove(doctor);
        }

        await _context.SaveChangesAsync();

        // Смяна на парола, само ако е въведена нова
        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            var token =
                await _userManager.GeneratePasswordResetTokenAsync(user);

            var passwordResult =
                await _userManager.ResetPasswordAsync(
                    user,
                    token,
                    model.Password);

            if (!passwordResult.Succeeded)
            {
                await transaction.RollbackAsync();
                AddIdentityErrors(passwordResult);
                return View(model);
            }
        }

        await transaction.CommitAsync();

        TempData["Success"] = "Потребителят е редактиран успешно.";

        return RedirectToAction(nameof(Index));
    }

    // ИЗТРИВАНЕ - GET
    [HttpGet("/Admin/Users/Delete/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        var roles = await _userManager.GetRolesAsync(user);

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.OwnerId == user.Id);

        var model = new AdminUserListItemViewModel
        {
            Id = user.Id,
            FirstName = user.FirstName ?? "",
            LastName = user.LastName ?? "",
            Email = user.Email ?? "",
            Role = roles.FirstOrDefault() ?? "",
            Uin = doctor?.Uin ?? "",
            CodSpec = doctor?.CodSpec ?? "",
            Address = doctor?.Address ?? ""
        };

        return View(model);
    }

    // ИЗТРИВАНЕ - POST
    [HttpPost("/Admin/Users/Delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        // Не позволяваме администраторът да изтрие себе си.
        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["Error"] = "Не можете да изтриете собствения си профил.";
            return RedirectToAction(nameof(Index));
        }

        var roles = await _userManager.GetRolesAsync(user);

        // Не позволяваме изтриване на последния администратор.
        if (roles.Contains("Administrator"))
        {
            var administrators =
                await _userManager.GetUsersInRoleAsync("Administrator");

            if (administrators.Count <= 1)
            {
                TempData["Error"] =
                    "Не можете да изтриете последния администратор.";

                return RedirectToAction(nameof(Index));
            }
        }

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.OwnerId == user.Id);

        if (await UserHasRelatedRecordsAsync(user.Id, doctor?.Id))
        {
            TempData["Error"] =
                "Потребителят не може да бъде изтрит, защото има свързани записи в системата.";

            return RedirectToAction(nameof(Index));
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        if (doctor != null)
        {
            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
        }

        var deleteResult = await _userManager.DeleteAsync(user);

        if (!deleteResult.Succeeded)
        {
            await transaction.RollbackAsync();

            TempData["Error"] = string.Join(
                " ",
                deleteResult.Errors.Select(e => e.Description));

            return RedirectToAction(nameof(Index));
        }

        await transaction.CommitAsync();

        TempData["Success"] = "Потребителят е изтрит успешно.";

        return RedirectToAction(nameof(Index));
    }

    // ПРОВЕРКИ

    private void ValidateRole(string role)
    {
        if (role != "User" && role != "Administrator")
        {
            ModelState.AddModelError(
                nameof(role),
                "Невалидна роля.");
        }
    }

    private void ValidateDoctorData(
    string uin,
    string codSpec,
    string address)
    {
        if (string.IsNullOrWhiteSpace(uin))
            ModelState.AddModelError(nameof(AdminUserCreateViewModel.Uin), "Въведете УИН.");

        if (string.IsNullOrWhiteSpace(codSpec))
            ModelState.AddModelError(nameof(AdminUserCreateViewModel.CodSpec), "Въведете специалност.");

        if (string.IsNullOrWhiteSpace(address))
            ModelState.AddModelError(nameof(AdminUserCreateViewModel.Address), "Въведете адрес.");
    }

    private async Task<bool> DoctorIsUsedAsync(int doctorId)
    {
        return await _context.AmbulatoryLists
                   .AnyAsync(a => a.DoctorId == doctorId)
               || await _context.Recipes
                   .AnyAsync(r => r.DoctorId == doctorId)
               || await _context.Schedules
                   .AnyAsync(s => s.DoctorId == doctorId);
    }

    private async Task<bool> UserHasRelatedRecordsAsync(
        string userId,
        int? doctorId)
    {
        var hasOwnedRecords =
            await _context.Patients.AnyAsync(p => p.OwnerId == userId)
            || await _context.Mkbs.AnyAsync(m => m.OwnerId == userId)
            || await _context.AmbulatoryLists.AnyAsync(a => a.OwnerId == userId)
            || await _context.Recipes.AnyAsync(r => r.OwnerId == userId)
            || await _context.Schedules.AnyAsync(s => s.OwnerId == userId);

        if (hasOwnedRecords)
            return true;

        if (doctorId.HasValue)
            return await DoctorIsUsedAsync(doctorId.Value);

        return false;
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError("", error.Description);
        }
    }
}