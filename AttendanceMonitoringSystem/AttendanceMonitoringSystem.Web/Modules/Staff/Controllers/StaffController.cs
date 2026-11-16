using Microsoft.AspNetCore.Mvc;
using PgrStudentManagement.Web.Modules.Attendance.Models;
using PgrStudentManagement.Web.Modules.Sessions.Models;
using PgrStudentManagement.Web.Modules.Staff.Services;

namespace PgrStudentManagement.Web.Modules.Staff.Controllers;

public class StaffController : Controller
{
    private readonly StaffService _staffService;

    public StaffController(StaffService supervisorService)
    {
        _staffService = supervisorService;
    }

    public async Task<IActionResult> Index(string staffNumber)
    {
        IReadOnlyList<StaffAssignment> staffAssignments = await _staffService.GetAssignmentsAsync(staffNumber);

        return View(staffAssignments);
    }

    [HttpGet]
    public async Task<IActionResult> SessionAsync(string sessionId)
    {
        IReadOnlyList<StudentAssignment> students = await _staffService.GetStudentsForSessionAsync(sessionId);

        return View(students);
    }

    [HttpPost]
    public async Task<IActionResult> StudentAttendanceStaff(string studentNumber, string sessionId, string staffNumber, Attended attendance)
    {
        await _staffService.StudentAttendanceStaffAsync(studentNumber, sessionId, staffNumber, attendance);

        return RedirectToAction(
            nameof(SessionAsync),
            new { sessionId });
    }
}
