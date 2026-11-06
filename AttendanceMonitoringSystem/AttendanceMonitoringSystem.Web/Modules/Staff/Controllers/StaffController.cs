using Microsoft.AspNetCore.Mvc;
using PgrStudentManagement.Web.Modules.Staff.Models;
using PgrStudentManagement.Web.Modules.Staff.Services;

namespace PgrStudentManagement.Web.Modules.Staff.Controllers;

public class StaffController : Controller
{
    private readonly StaffService _supervisorService;

    public StaffController(StaffService supervisorService)
    {
        _supervisorService = supervisorService;
    }

    public IActionResult Index()
    {
        var supervisors = _supervisorService.GetStaffMultiple();
        return View(supervisors);
    }

    public IActionResult Details(string TutorNumber)
    {
        var supervisor = _supervisorService.GetStaff(TutorNumber);
        if (supervisor is null)
        {
            return View("SupervisorNotFound");
        }

        return View(supervisor);
    }
}
