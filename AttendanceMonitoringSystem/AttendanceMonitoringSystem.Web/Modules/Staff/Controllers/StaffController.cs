using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AttendanceMonitoringSystem.Adapters.Web.Staff.Models;
using AttendanceMonitoringSystem.Business.Security;
using AttendanceMonitoringSystem.Web.Modules.Attendance.Models;
using AttendanceMonitoringSystem.Web.Modules.Sessions.Models;
using AttendanceMonitoringSystem.Web.Modules.Staff.Models;
using AttendanceMonitoringSystem.Web.Modules.Staff.Services;

namespace AttendanceMonitoringSystem.Web.Modules.Staff.Controllers;

public class StaffController : Controller
{
    private readonly StaffService _staffService;

    public StaffController(StaffService supervisorService)
    {
        _staffService = supervisorService;
    }

    [Authorize(Policy = AppPolicies.StaffGet)]
    public async Task<IActionResult> Index()
    {
        IReadOnlyList<StaffAssignment> staffAssignments = await _staffService.GetAssignmentsAsync(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "");

        return View(staffAssignments);
    }

    [HttpGet]
    [Authorize(Policy = AppPolicies.StaffSession)]
    public async Task<IActionResult> Session(string sessionId)
    {
        IReadOnlyList<StudentAssignment> students = await _staffService.GetStudentsForSessionAsync(sessionId);

        return View(students);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.StudentAttendanceStaff)]
    public async Task<IActionResult> StudentAttendanceStaff(string studentNumber, string sessionId, string staffNumber, Attended attendance)
    {
        await _staffService.StudentAttendanceStaffAsync(studentNumber, sessionId, User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "", attendance);

        return RedirectToAction(
            nameof(Session),
            new { sessionId });
    }

    [HttpGet]
    [Authorize(Policy = AppPolicies.StaffGet)]
    public async Task<IActionResult> Code(string sessionId)
    {
        CodeViewModel code = new CodeViewModel { Code = await _staffService.GetCode(sessionId) ?? "Code not found" };

        return View(code);
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult StaffLogin()
    {
        return View(new StaffLoginViewModel{});
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> StaffLogin(StaffLoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var valid = await _staffService.Login(model.StaffNumber, model.Password);

        if (!valid)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid username or password.");

            return View(model);
        }

        TeachingStaff? staff = await _staffService.GetStaffAsync(model.StaffNumber);

        if(staff == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid username or password.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Role,
                staff.Role.ToString()),
            
            new(ClaimTypes.NameIdentifier,
                staff.StaffNumber)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return RedirectToAction(nameof(Index),
            new { model.StaffNumber });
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
