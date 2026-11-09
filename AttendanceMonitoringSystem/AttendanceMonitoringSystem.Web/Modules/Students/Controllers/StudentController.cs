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

    public IActionResult Index()
    {
        var students = _studentService.GetStudent("S100001");

        return View(students);
    }

    [HttpPost]
    public IActionResult StudentAttendance(string studentNumber, string code)
    {
        _studentService.StudentAttendance(studentNumber, code);

        var students = _studentService.GetStudent(studentNumber);

        return RedirectToAction(
            nameof(Index));
    }
}
