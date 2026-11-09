using Microsoft.AspNetCore.Mvc;
using PgrStudentManagement.Web.Modules.Attendance.Services;


namespace PgrStudentManagement.Web.Modules.Attendance.Controllers;

public class SessionController : Controller
{
    private readonly SessionService _sessionService;

    public SessionController(SessionService sessionService)
    {
        _sessionService = sessionService;
    }
    
    [HttpGet]
    public IActionResult StaffSessions(string staffNumber)
    {
        var studentsSessions = _sessionService.GetStaffAssignments(staffNumber);

        return View(studentsSessions);
    }

    [HttpGet]
    public IActionResult GetStudentsForSession(string sessionId)
    {
        var students = _sessionService.GetStudentsForSession(sessionId);

        return View(students);
    }

    [HttpPost]
    public IActionResult MarkStudentAttendance(string studentNumber, string code)
    {
        var studentsSessions = _sessionService.LogStudentAttendanceStudent(studentNumber, code);

        return RedirectToAction("Student");
    }

    [HttpPost]
    public IActionResult MarkStudentAttendanceStaff(string studentNumber, string sessionId, string staffNumber, bool mark)
    {
        var studentsSessions = _sessionService.LogStudentAttendanceStaff(studentNumber, sessionId, staffNumber, mark);

        return RedirectToAction(
            nameof(StaffSessions));
    }

}
