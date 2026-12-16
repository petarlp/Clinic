using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Clinic.API.Areas.Admin.Controllers;

[Area("Admin")]

[Authorize(
    AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme,
    Roles = "Administrator")]

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}