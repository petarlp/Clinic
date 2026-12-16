
using System.Security.Claims;
using Clinic.API.Areas.Admin.Models;
using Clinic.API.Models.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.API.Areas.Admin.Controllers;

[Area("Admin")]
[AllowAnonymous]
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(AdminLoginViewModel model)
    {
        Console.WriteLine("=== ADMIN LOGIN POST ===");
        Console.WriteLine($"Email: {model.Email}");

        if (!ModelState.IsValid)
        {
            Console.WriteLine("MODEL INVALID");

            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(
            model.Email.Trim());

        if (user == null)
        {
            Console.WriteLine("USER NOT FOUND");

            ModelState.AddModelError(
                "",
                "Невалиден имейл или парола.");

            return View(model);
        }

        var validPassword = await _userManager.CheckPasswordAsync(
            user, model.Password);

        if (!validPassword)
        {
            Console.WriteLine("INVALID PASSWORD");

            ModelState.AddModelError(
                "",
                "Невалиден имейл или парола.");

            return View(model);
        }

        var isAdmin = await _userManager.IsInRoleAsync(
            user, "Administrator");

        if (!isAdmin)
        {
            Console.WriteLine("USER IS NOT ADMIN");

            ModelState.AddModelError(
                "",
                "Нямате администраторски достъп.");

            return View(model);
        }

        Console.WriteLine("LOGIN SUCCESS");

        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Name, user.UserName ?? user.Email ?? ""),
        new Claim(ClaimTypes.Email, user.Email ?? ""),
        new Claim(ClaimTypes.Role, "Administrator")
    };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            });

        return RedirectToAction(
            "Index",
            "Dashboard",
            new { area = "Admin" });
    }


    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
