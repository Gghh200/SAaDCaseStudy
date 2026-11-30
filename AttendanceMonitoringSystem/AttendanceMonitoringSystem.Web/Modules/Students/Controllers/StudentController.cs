using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AttendanceMonitoringSystem.Adapters.Web.Student.Models;
using AttendanceMonitoringSystem.Business.Security;
using AttendanceMonitoringSystem.Web.Modules.Students.Models;
using AttendanceMonitoringSystem.Web.Modules.Students.Services;

namespace AttendanceMonitoringSystem.Web.Modules.Students.Controllers;

public class StudentController : Controller
{
    private readonly StudentService _studentService;

    public StudentController(StudentService studentService)
    {
        _studentService = studentService;
    }

    [Authorize(Policy = AppPolicies.StudentsGet)]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(new StudentAttendanceViewModel{});
    }

    [Authorize(Policy = AppPolicies.StudentAttendance)]
    [HttpPost]
    public async Task<IActionResult> Index(StudentAttendanceViewModel model)
    {
        var valid = await _studentService.StudentAttendance(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "", model.Code);

        if (!valid)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid code");

            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult StudentLogin()
    {
        return View(new StudentLoginViewModel{});
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> StudentLogin(StudentLoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var valid = await _studentService.Login(model.StudentNumber, model.Password);

        if (!valid)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid username or password.");

            return View(model);
        }

        Student? student = await _studentService.GetStudentAsync(model.StudentNumber);

        if(student == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid username or password.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Role,
                student.Role.ToString()),

            new(ClaimTypes.NameIdentifier,
                student.StudentNumber)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return RedirectToAction(nameof(Index),
            new { model.StudentNumber });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction(
            "Index");
    }

    [AllowAnonymous]
    [HttpGet("access-denied")]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
