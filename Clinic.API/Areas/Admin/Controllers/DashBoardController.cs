
using Clinic.API.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic.API.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(
    AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme,
    Roles = "Administrator")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    //public async Task<IActionResult> Index()
    //{
    //    ViewBag.UsersCount = await _context.Users.CountAsync();
    //    ViewBag.DoctorsCount = await _context.Doctors.CountAsync();
    //    ViewBag.PatientsCount = await _context.Patients.CountAsync();
    //    ViewBag.MkbsCount = await _context.Mkbs.CountAsync();
    //    ViewBag.MedicamentsCount = await _context.Medicaments.CountAsync();

    //    return View();
    //}

    public async Task<IActionResult> Index()
    {
        ViewBag.DatabaseName = _context.Database.GetDbConnection().Database;
        ViewBag.DatabaseServer = _context.Database.GetDbConnection().DataSource;

        ViewBag.UsersCount = await _context.Users.CountAsync();
        ViewBag.DoctorsCount = await _context.Doctors.CountAsync();
        ViewBag.PatientsCount = await _context.Patients.CountAsync();
        ViewBag.MkbsCount = await _context.Mkbs.CountAsync();
        ViewBag.MedicamentsCount = await _context.Medicaments.CountAsync();

        return View();
    }
}
