using Microsoft.AspNetCore.Mvc;
using PgrStudentManagement.Web.Modules.Students.Models;
using PgrStudentManagement.Web.Modules.Students.Services;

namespace PgrStudentManagement.Web.Modules.Students.Controllers;

public class StudentController : Controller
{
    private readonly StudentService _studentService;

    public StudentController(StudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<IActionResult> Index(string studentNumber)
    {
        var students = await _studentService.GetStudentAsync(studentNumber);

        return View(students);
    }

    [HttpPost]
    public async Task<IActionResult> StudentAttendance(string studentNumber, string code)
    {
        await _studentService.StudentAttendance(studentNumber, code);

        return RedirectToAction(
            nameof(Index));
    }
}
