using Clinic.API.Data;
using Clinic.API.Models.DTOs;
using Clinic.API.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic.API.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Administrator")]
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _context;

    public UsersController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    // GET: api/Users
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userManager.Users.ToListAsync();

        var doctors = await _context.Doctors
            .AsNoTracking()
            .ToListAsync();

        var result = new List<object>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var doctor = doctors.FirstOrDefault(
                d => d.OwnerId == user.Id);

            result.Add(new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                Roles = roles,
                Uin = doctor?.Uin ?? "",
                CodSpec = doctor?.CodSpec ?? "",
                Address = doctor?.Address ?? ""
            });
        }

        return Ok(result);
    }

    // POST: api/Users
    [HttpPost]
    public async Task<IActionResult> Create(
        AdminCreateUserRequest request)
    {
        var allowedRoles = new[] { "User", "Administrator" };

        if (!allowedRoles.Contains(request.Role))
        {
            return BadRequest(new
            {
                message = "Невалидна роля."
            });
        }

        if (!await _roleManager.RoleExistsAsync(request.Role))
        {
            return BadRequest(new
            {
                message = "Избраната роля не съществува."
            });
        }

        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName) ||
            string.IsNullOrWhiteSpace(request.Email))
        {
            return BadRequest(new
            {
                message = "Попълнете всички задължителни полета."
            });
        }

        if (request.Role == "User")
        {
            if (string.IsNullOrWhiteSpace(request.Uin) ||
                string.IsNullOrWhiteSpace(request.CodSpec) ||
                string.IsNullOrWhiteSpace(request.Address))
            {
                return BadRequest(new
                {
                    message = "Попълнете всички данни за лекаря."
                });
            }
        }

        var existingUser = await _userManager.FindByEmailAsync(
            request.Email.Trim());

        if (existingUser != null)
        {
            return Conflict(new
            {
                message = "Този имейл вече е регистриран."
            });
        }

        var user = new ApplicationUser
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(
            user, request.Password);

        if (!createResult.Succeeded)
        {
            return BadRequest(new
            {
                errors = createResult.Errors.Select(e => e.Description)
            });
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user, request.Role);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            return BadRequest(new
            {
                errors = roleResult.Errors.Select(e => e.Description)
            });
        }

        // Създаване на лекарски профил.
        if (request.Role == "User")
        {
            var doctor = new Doctor
            {
                Name = $"{user.FirstName} {user.LastName}",
                Uin = request.Uin!.Trim(),
                CodSpec = request.CodSpec!.Trim(),
                Address = request.Address!.Trim(),
                OwnerId = user.Id
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
        }

        return Ok(new
        {
            message = "Потребителят е създаден успешно.",
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email,
            Role = request.Role
        });
    }

    // PUT: api/Users/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        string id,
        AdminUpdateUserRequest request)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
        {
            return NotFound(new
            {
                message = "Потребителят не е намерен."
            });
        }

        var allowedRoles = new[] { "User", "Administrator" };

        if (!allowedRoles.Contains(request.Role))
        {
            return BadRequest(new
            {
                message = "Невалидна роля."
            });
        }

        if (!await _roleManager.RoleExistsAsync(request.Role))
        {
            return BadRequest(new
            {
                message = "Избраната роля не съществува."
            });
        }

        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName) ||
            string.IsNullOrWhiteSpace(request.Email))
        {
            return BadRequest(new
            {
                message = "Попълнете всички задължителни полета."
            });
        }

        // Проверка на новата парола преди промяна на данните.
        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            if (request.Password.Length < 6)
            {
                return BadRequest(new
                {
                    message = "Новата парола трябва да бъде поне 6 символа."
                });
            }
        }

        // Проверка за дублиран имейл.
        var existingUser = await _userManager.FindByEmailAsync(
            request.Email.Trim());

        if (existingUser != null && existingUser.Id != id)
        {
            return Conflict(new
            {
                message = "Този имейл вече е регистриран."
            });
        }

        // Проверка на лекарските данни.
        if (request.Role == "User")
        {
            if (string.IsNullOrWhiteSpace(request.Uin) ||
                string.IsNullOrWhiteSpace(request.CodSpec) ||
                string.IsNullOrWhiteSpace(request.Address))
            {
                return BadRequest(new
                {
                    message = "Попълнете всички данни за лекаря."
                });
            }
        }

        // Основни данни на потребителя.
        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.Email = request.Email.Trim();
        user.UserName = request.Email.Trim();

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            return BadRequest(new
            {
                errors = updateResult.Errors.Select(e => e.Description)
            });
        }

        // Смяна на парола, само ако е въведена нова.
        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var passwordResult = await _userManager.ResetPasswordAsync(
                user,
                token,
                request.Password);

            if (!passwordResult.Succeeded)
            {
                return BadRequest(new
                {
                    errors = passwordResult.Errors.Select(e => e.Description)
                });
            }
        }

        // Промяна на ролята.
        var currentRoles = await _userManager.GetRolesAsync(user);

        if (!currentRoles.Contains(request.Role))
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(
                user, currentRoles);

            if (!removeResult.Succeeded)
            {
                return BadRequest(new
                {
                    errors = removeResult.Errors.Select(e => e.Description)
                });
            }

            var addResult = await _userManager.AddToRoleAsync(
                user, request.Role);

            if (!addResult.Succeeded)
            {
                return BadRequest(new
                {
                    errors = addResult.Errors.Select(e => e.Description)
                });
            }
        }

        // Обновяване или създаване на лекарски профил.
        if (request.Role == "User")
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.OwnerId == user.Id);

            if (doctor == null)
            {
                doctor = new Doctor
                {
                    Name = $"{user.FirstName} {user.LastName}",
                    Uin = request.Uin!.Trim(),
                    CodSpec = request.CodSpec!.Trim(),
                    Address = request.Address!.Trim(),
                    OwnerId = user.Id
                };

                _context.Doctors.Add(doctor);
            }
            else
            {
                doctor.Name = $"{user.FirstName} {user.LastName}";
                doctor.Uin = request.Uin!.Trim();
                doctor.CodSpec = request.CodSpec!.Trim();
                doctor.Address = request.Address!.Trim();
            }

            await _context.SaveChangesAsync();
        }

        return Ok(new
        {
            message = "Потребителят е редактиран успешно.",
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email,
            Role = request.Role
        });
    }
}
