using Clinic.API.Models.DTOs;
using Clinic.API.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.API.Controllers;

[Authorize(Roles = "Administrator")]
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // GET: api/Users
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = _userManager.Users.ToList();
        var result = new List<object>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            result.Add(new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                Roles = roles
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
            return BadRequest(new
            {
                message = "Невалидна роля."
            });

        if (!await _roleManager.RoleExistsAsync(request.Role))
            return BadRequest(new
            {
                message = "Избраната роля не съществува."
            });

        var existingUser = await _userManager.FindByEmailAsync(
            request.Email);

        if (existingUser != null)
            return Conflict(new
            {
                message = "Този имейл вече е регистриран."
            });

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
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
}

