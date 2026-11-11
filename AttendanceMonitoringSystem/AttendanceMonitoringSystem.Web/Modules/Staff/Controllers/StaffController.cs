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

    public IActionResult Index(string staffNumber)
    {
        IReadOnlyList<StaffAssignment> staffAssignments = _staffService.GetAssignments(staffNumber);

        return View(staffAssignments);
    }

    [HttpGet]
    public IActionResult Session(string sessionId)
    {
        IReadOnlyList<StudentAssignment> students = _staffService.GetStudentsForSession(sessionId);

        return View(students);
    }

    [HttpPost]
    public IActionResult StudentAttendanceStaff(string studentNumber, string sessionId, string staffNumber, Attended attendance)
    {
        _staffService.StudentAttendanceStaff(studentNumber, sessionId, staffNumber, attendance);

        return RedirectToAction(
            nameof(Session),
            new { sessionId });
    }
}
