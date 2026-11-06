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
        var students = _studentService.GetStudents();

        return View(students);
    }

    public IActionResult Details(string studentNumber)
    {
        var student = _studentService.GetStudent(studentNumber);

        if (student is null)
        {
            return View("StudentNotFound");
        }

        return View(student);
    }
}
