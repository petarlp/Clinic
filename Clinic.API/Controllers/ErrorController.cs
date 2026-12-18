
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.API.Controllers;

[AllowAnonymous]
[Route("Error")]
public class ErrorController : Controller
{
    [HttpGet("{statusCode:int}")]
    public IActionResult HandleError(int statusCode)
    {
        var exceptionFeature =
            HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        var statusCodeFeature =
            HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

        var originalPath =
            exceptionFeature?.Path ?? statusCodeFeature?.OriginalPath ?? "";

        // API заявките трябва да получават ProblemDetails, не HTML.
        if (originalPath.StartsWith("/api", StringComparison.OrdinalIgnoreCase))
        {
            return Problem(
                statusCode: statusCode,
                title: statusCode switch
                {
                    404 => "Ресурсът не е намерен.",
                    403 => "Нямате достъп до този ресурс.",
                    500 => "Възникна вътрешна грешка.",
                    _ => "Възникна грешка при обработката на заявката."
                });
        }

        

        Response.StatusCode = statusCode;

        return statusCode switch
        {
            404 => View("~/Areas/Admin/Views/Shared/Error404.cshtml"),
            500 => View("~/Areas/Admin/Views/Shared/Error500.cshtml"),
            _ => View("~/Areas/Admin/Views/Shared/Error404.cshtml")
        };
    }
}
