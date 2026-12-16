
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
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // GET: /Admin/Account/Login
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true &&
            User.IsInRole("Administrator"))
        {
            return RedirectToAction(
                "Index",
                "Dashboard",
                new { area = "Admin" });
        }

        return View(new AdminLoginViewModel());
    }

    // POST: /Admin/Account/Login
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(AdminLoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(
            model.Email.Trim());

        if (user == null)
        {
            ModelState.AddModelError(
                "",
                "Невалиден имейл или парола.");

            return View(model);
        }

        // Проверка за заключен акаунт
        if (await _userManager.IsLockedOutAsync(user))
        {
            ModelState.AddModelError(
                "",
                "Акаунтът е временно заключен. Опитайте по-късно.");

            return View(model);
        }

        // Проверка на паролата
        var validPassword = await _userManager.CheckPasswordAsync(
            user,
            model.Password);

        if (!validPassword)
        {
            await _userManager.AccessFailedAsync(user);

            ModelState.AddModelError(
                "",
                "Невалиден имейл или парола.");

            return View(model);
        }

        // Проверка за администраторска роля
        var isAdmin = await _userManager.IsInRoleAsync(
            user,
            "Administrator");

        if (!isAdmin)
        {
            ModelState.AddModelError(
                "",
                "Нямате администраторски достъп.");

            return View(model);
        }

        // Нулиране на броя неуспешни опити
        await _userManager.ResetAccessFailedCountAsync(user);

        // Създаване на Claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(
                ClaimTypes.Name,
                user.UserName ?? user.Email ?? ""),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Role, "Administrator")
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        // Вход чрез MVC Cookie
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8),
                AllowRefresh = true
            });

        return RedirectToAction(
            "Index",
            "Dashboard",
            new { area = "Admin" });
    }

    // POST: /Admin/Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(
        AuthenticationSchemes =
            CookieAuthenticationDefaults.AuthenticationScheme,
        Roles = "Administrator")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction(
            "Login",
            "Account",
            new { area = "Admin" });
    }

    // GET: /Admin/Account/AccessDenied
    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
